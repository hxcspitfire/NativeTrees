# Unity MVP Minimal Template (UGUI)

A minimal, runnable MVP template for Unity UI with a Counter example.

## Structure
- Assets/Scripts/App/Bootstrapper.cs
- Assets/Scripts/Configs/CounterConfig.cs (ScriptableObject)
- Assets/Scripts/Domain/UseCases/IncrementCounterUseCase.cs
- Assets/Scripts/UI/Counter/CounterState.cs
- Assets/Scripts/UI/Counter/ICounterView.cs
- Assets/Scripts/UI/Counter/CounterView.cs (MonoBehaviour)
- Assets/Scripts/UI/Counter/CounterPresenter.cs (plain C#)

## How to Run
1. Open the `UnityMvpTemplate` folder as a Unity project (or copy its `Assets` into your project).
2. Create a scene (e.g., `CounterScene`).
3. In Hierarchy, add:
   - Canvas
     - Text (legacy) → assign to `CounterView.counterText`
     - Button → assign to `CounterView.incrementButton`
   - Empty GameObject → add `CounterView` component
   - Empty GameObject → add `Bootstrapper` component
4. Create a `CounterConfig` asset: Right click in Project → Create → Configs → CounterConfig. Set `Min` and `Max`.
5. Assign references on `Bootstrapper`:
   - `counterView`: drag the `CounterView` object
   - `counterConfig`: drag the `CounterConfig` asset
6. Press Play. The button increments the counter until `Max`. Button disables at max.

## Notes
- View only renders and emits events; Presenter holds state and logic.
- You can replace UGUI Text with TextMeshPro (update field types and assignment).
- Extend by adding new UseCases, immutable States, Views, and Presenters. For multi-screen flows, introduce a Coordinator/Router.