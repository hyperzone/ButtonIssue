## [Bug] [Android] TouchBehavior crashes with MethodAccessException on .NET 10 / MAUI 10.0.40


## Description

When a `TouchBehavior` is attached to any `VisualElement` on Android, the app crashes
immediately when the view is loaded with a `System.MethodAccessException`.

The exception indicates that `TouchBehavior.OnAttachedTo` internally calls
`Microsoft.Maui.Platform.ViewExtensions.GetParentOfType<Android.Views.ViewGroup>(Android.Views.View)`,
which is inaccessible (likely `internal`) in `Microsoft.Maui.Controls 10.0.40`.

This crash does **not** occur on iOS.

## Steps to Reproduce

1. Create a .NET MAUI 10 project targeting Android
2. Add `CommunityToolkit.Maui 14.0.0`
3. Add a `TouchBehavior` to any `VisualElement`, e.g.:

  ```xml
  <Grid>
      <Grid.Behaviors>
          <toolkit:TouchBehavior
              Command="{Binding SomeCommand}"
              PressedOpacity="0.5" />
      </Grid.Behaviors>
  </Grid>

  4. Navigate to the page containing that element on Android
  5. The app crashes immediately with a FATAL EXCEPTION

  Expected Behavior

  TouchBehavior attaches successfully and the user can interact with the element.

  Actual Behavior

  The app crashes with:

  FATAL EXCEPTION: main
  Process: com.daze.ble, PID: 15077
  android.runtime.JavaProxyThrowable: [System.MethodAccessException]:
  Method `Microsoft.Maui.Platform.ViewExtensions.GetParentOfType[Android.Views.ViewGroup](Android.Views.View)'
  is inaccessible from method `CommunityToolkit.Maui.Behaviors.TouchBehavior.OnAttachedTo(Microsoft.Maui.Controls.VisualElement,Android.Views.View)'
      at CommunityToolkit.Maui.Behaviors.TouchBehavior.OnAttachedTo(TouchBehavior.android.cs:44)
      at Microsoft.Maui.Controls.PlatformBehavior`2.OnLoaded(PlatformBehavior.cs:107)
      at Microsoft.Maui.Controls.VisualElement.SendLoaded(VisualElement.cs:2362)
      at Microsoft.Maui.Controls.VisualElement.SendLoaded(VisualElement.cs:2355)
      at Microsoft.Maui.Platform.ViewExtensions+<>c__DisplayClass44_0.<OnLoaded>b__2(ViewExtensions.cs:600)
      at Android.Views.View+IOnAttachStateChangeListenerImplementor.OnViewAttachedToWindow
      ...

  Environment

  ┌─────────────────────────┬─────────────────┐
  │        Component        │     Version     │
  ├─────────────────────────┼─────────────────┤
  │ CommunityToolkit.Maui   │ 14.0.0          │
  ├─────────────────────────┼─────────────────┤
  │ Microsoft.Maui.Controls │ 10.0.40         │
  ├─────────────────────────┼─────────────────┤
  │ .NET SDK                │ 10.0.103        │
  ├─────────────────────────┼─────────────────┤
  │ Target framework        │ net10.0-android │
  ├─────────────────────────┼─────────────────┤
  │ Android min API         │ 29              │
  ├─────────────────────────┼─────────────────┤
  │ Platform affected       │ Android only    │
  └─────────────────────────┴─────────────────┘

  Root Cause (hypothesis)

  TouchBehavior.OnAttachedTo calls ViewExtensions.GetParentOfType<ViewGroup>() at line 44
  of TouchBehavior.android.cs. This method appears to have become internal or changed
  its access modifier in Microsoft.Maui.Controls 10.0.40, breaking the call from
  CommunityToolkit.Maui's assembly.

  Workaround

  Replace TouchBehavior with TapGestureRecognizer where a simple command binding is sufficient:

  <Grid>
      <Grid.GestureRecognizers>
          <TapGestureRecognizer Command="{Binding SomeCommand}" />
      </Grid.GestureRecognizers>
  </Grid>
