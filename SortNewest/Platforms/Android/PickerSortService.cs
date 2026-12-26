using Android.AccessibilityServices;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Views.Accessibility;

namespace SortNewest;

[Service(Name = "com.companyname.SortNewest.PickerSortService", Label = "@string/picker_service_name",
    Permission = "android.permission.BIND_ACCESSIBILITY_SERVICE", Exported = true)]
[IntentFilter(new[] { "android.accessibilityservice.AccessibilityService" })]
[MetaData("android.accessibilityservice", Resource = "@xml/picker_accessibility_service")]
public sealed class PickerSortService : AccessibilityService
{
    private enum Stage { Idle, Overflow, SortChoices, Confirm }

    private readonly Handler _handler = new(Looper.MainLooper!);
    private Stage _stage;
    private bool _scheduled;
    private bool _sessionCompleted;
    private int _polls;
    private PickerSortOption _sortOption = PickerSortOptions.Default;
    private PickerSortLabels _labels = PickerSortLabels.English(PickerSortOptions.Default);

    public static bool Connected { get; private set; }

    private static bool IsFiles(string? packageName) =>
        packageName is "com.google.android.documentsui" or "com.android.documentsui";

    protected override void OnServiceConnected()
    {
        base.OnServiceConnected();
        Connected = true;
        SetStatus("Accessibility connected. Waiting for the stock Files picker.");
        Schedule();
    }

    public override void OnAccessibilityEvent(AccessibilityEvent? e)
    {
        if (e is null)
            return;

        if (!PickerSettings.Enabled)
        {
            Reset();
            return;
        }

        if (!IsFiles(e.PackageName?.ToString()))
        {
            if (e.EventType == EventTypes.WindowStateChanged)
            {
                using var root = RootInActiveWindow;
                if (root is not null && !IsFiles(root.PackageName?.ToString()))
                    Reset();
            }
            return;
        }

        Schedule();
    }

    private void Schedule()
    {
        if (_scheduled || !PickerSettings.Enabled)
            return;

        _scheduled = true;
        _handler.PostDelayed(Tick, 300);
    }

    private void Tick()
    {
        _scheduled = false;
        if (!PickerSettings.Enabled)
        {
            Reset();
            return;
        }

        try
        {
            using var root = RootInActiveWindow;
            if (root is null)
                return;
            if (!IsFiles(root.PackageName?.ToString()))
            {
                Reset();
                return;
            }

            if (_stage == Stage.Idle)
            {
                if (_sessionCompleted)
                    return;

                if (IsSaveMode(root))
                {
                    Finish("Save screen detected; sorting skipped.");
                    return;
                }

                _sortOption = PickerSortOptions.From(PickerSettings.SortOrder);
                _labels = PickerSortLabels.Load(this, root.PackageName!.ToString()!, _sortOption);

                // Never select items by matching arbitrary file names in the directory list.
                if (HasChoiceDialog(root))
                {
                    _stage = Stage.SortChoices;
                }
                else if (ClickSortIcon(root) || ClickSortMenu(root))
                {
                    _stage = Stage.SortChoices;
                    SetStatus($"Opened Sort by...; waiting for {_sortOption.DisplayName}.");
                }
                else if (Visit(root, node => IsOverflow(node) && Click(node)))
                {
                    _stage = Stage.Overflow;
                    SetStatus("Opened Files options menu.");
                }
                else
                {
                    // The toolbar may not be drawn yet, so look again for a few seconds before giving up.
                    if (++_polls < 12)
                        Schedule();
                    else
                        Finish("Files detected, but the More options control was not recognized. No action taken.");
                    return;
                }
                _polls = 0;
            }
            else if (_stage == Stage.Overflow)
            {
                if (ClickSortMenu(root))
                {
                    _stage = Stage.SortChoices;
                    _polls = 0;
                    SetStatus($"Opened Sort by...; waiting for {_sortOption.DisplayName}.");
                }
            }
            else if (_stage == Stage.SortChoices)
            {
                bool alreadySelected = false;
                bool found = HasChoiceDialog(root) && Visit(root, node =>
                {
                    if (!IsTargetChoice(node))
                        return false;

                    alreadySelected = IsChecked(node);
                    return Click(node);
                });
                if (found)
                {
                    _stage = Stage.Confirm;
                    _polls = 0;
                    SetStatus(alreadySelected
                        ? $"{_sortOption.DisplayName} is already selected."
                        : $"Tapped {_sortOption.DisplayName}.");
                }
            }
            else if (_stage == Stage.Confirm)
            {
                if (!HasChoiceDialog(root))
                {
                    Finish($"{_sortOption.DisplayName} selected; sort dialog closed.");
                    return;
                }

                if (Visit(root, node => node.ViewIdResourceName == "android:id/button1" && Click(node)))
                {
                    Finish($"{_sortOption.DisplayName} selected and confirmed.");
                    return;
                }

                if (_polls >= 3)
                {
                    Finish($"{_sortOption.DisplayName} selected. Close the sort dialog manually if it remains open.");
                    return;
                }
            }

            if (++_polls >= 12)
            {
                Finish("Stopped: expected sort controls were not found. Check the labels and close any open menu manually.");
                return;
            }
            Schedule();
        }
        catch (Java.Lang.IllegalStateException)
        {
            Finish("Files changed while sorting. Reopen the picker to try again.");
        }
        catch (Java.Lang.SecurityException)
        {
            Finish("Android denied access to the picker. Check the accessibility service permission.");
        }
    }

    // Only the save screen (ACTION_CREATE_DOCUMENT) has an editable file name with this ID.
    // The Save button's android:id/button1 is also used by the folder picker, so it is not a safe signal.
    private static bool IsSaveMode(AccessibilityNodeInfo root) => Visit(root, node =>
        node.ViewIdResourceName == "android:id/title" &&
        node.ClassName?.ToString() == "android.widget.EditText");

    private bool ClickSortMenu(AccessibilityNodeInfo root) => Visit(root, node =>
        node.ViewIdResourceName is "android:id/title" or "com.google.android.documentsui:id/title" or "com.android.documentsui:id/title" &&
        Exact(node.Text?.ToString(), _labels.SortMenu) &&
        IsInMenu(node) && Click(node));

    // The folder picker (ACTION_OPEN_DOCUMENT_TREE) shows sorting as a toolbar icon, not in the options menu.
    private static bool ClickSortIcon(AccessibilityNodeInfo root) => Visit(root, node =>
        node.ViewIdResourceName is "com.google.android.documentsui:id/option_menu_sort" or "com.android.documentsui:id/option_menu_sort" &&
        Click(node));

    private static bool IsInMenu(AccessibilityNodeInfo node, int depth = 0)
    {
        if (node.ClassName?.ToString() == "android.widget.ListView")
            return true;
        if (depth >= 4)
            return false;
        using var parent = node.Parent;
        return parent is not null && IsInMenu(parent, depth + 1);
    }

    private bool IsOverflow(AccessibilityNodeInfo node) =>
        node.VisibleToUser && node.Enabled &&
        (node.ClassName?.ToString() is "android.widget.ImageButton" or "android.widget.ImageView") &&
        (Exact(node.ContentDescription?.ToString(), _labels.Overflow) ||
         (_labels.Overflow == PickerSortLabels.EnglishOverflow &&
          Exact(node.ContentDescription?.ToString(), "More")));

    private bool HasChoiceDialog(AccessibilityNodeInfo root) => Visit(root, IsTargetChoice);

    private bool IsTargetChoice(AccessibilityNodeInfo node) =>
        Exact(node.Text?.ToString(), _labels.SortChoice) &&
        (node.Checkable || node.ClassName?.ToString() is "android.widget.CheckedTextView" or "android.widget.RadioButton" ||
         node.ViewIdResourceName is "android:id/text1");

    private static bool Exact(string? actual, string expected) =>
        PickerSortLabels.Matches(actual, expected);

    private static bool IsChecked(AccessibilityNodeInfo node)
    {
        if (node.Checked || node.Selected)
            return true;
        using var parent = node.Parent;
        return parent is not null && (parent.Checked || parent.Selected);
    }

    private static bool Click(AccessibilityNodeInfo node, int depth = 0)
    {
        if (!node.VisibleToUser || !node.Enabled)
            return false;
        if (node.Clickable && node.PerformAction(global::Android.Views.Accessibility.Action.Click))
            return true;
        if (depth >= 3)
            return false;
        using var parent = node.Parent;
        return parent is not null && Click(parent, depth + 1);
    }

    private static bool Visit(AccessibilityNodeInfo root, Func<AccessibilityNodeInfo, bool> predicate, int depth = 0)
    {
        if (depth > 40)
            return false;
        if (root.VisibleToUser && predicate(root))
            return true;
        for (int i = 0; i < root.ChildCount; i++)
        {
            using var child = root.GetChild(i);
            if (child is not null && Visit(child, predicate, depth + 1))
                return true;
        }
        return false;
    }

    private void Finish(string message)
    {
        _sessionCompleted = true;
        _stage = Stage.Idle;
        _polls = 0;
        SetStatus(message);
    }

    private static void SetStatus(string message) => PickerSettings.LastStatus = message;

    private void Reset()
    {
        _handler.RemoveCallbacksAndMessages(null);
        _scheduled = false;
        _stage = Stage.Idle;
        _polls = 0;
        _sessionCompleted = false;
    }

    public override void OnInterrupt()
    {
        Reset();
        SetStatus("Accessibility interrupted; waiting for Files.");
    }

    public override void OnDestroy()
    {
        Connected = false;
        Reset();
        _handler.Dispose();
        base.OnDestroy();
    }
}
