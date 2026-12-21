using Plugin.Maui.PrivacyGlass.Handlers;

namespace Plugin.Maui.PrivacyGlass.Controls;

/// <summary>
/// Hosts content and obscures it while <see cref="IsProtected"/> is <see langword="true"/>.
/// </summary>
public partial class PrivacyGlassView : ContentView, IPrivacyGlass
{
	private readonly PrivacyGlassSpecificGrid _container;
	private readonly ContentView _overlay;
	private readonly BoxView _fallbackCover;
	private readonly ContentView _content;
	private bool _reparentingContent;
	private bool _protectionApplied;

	/// <summary>
	/// Identifies the <see cref="IsProtected"/> bindable property.
	/// </summary>
	public static readonly BindableProperty IsProtectedProperty = BindableProperty.Create(
		nameof(IsProtected),
		typeof(bool),
		typeof(PrivacyGlassView),
		true,
		propertyChanged: OnIsProtectedChanged
	);

	/// <summary>
	/// Gets or sets whether the hosted content is obscured.
	/// </summary>
	/// <remarks>
	/// The default value is <see langword="true"/> so content stays covered until the caller opts in.
	/// </remarks>
	public bool IsProtected
	{
		get => (bool)GetValue(IsProtectedProperty);
		set => SetValue(IsProtectedProperty, value);
	}

	/// <summary>
	/// Identifies the <see cref="ExcludeFromGlobalToggle"/> bindable property.
	/// </summary>
	public static readonly BindableProperty ExcludeFromGlobalToggleProperty = BindableProperty.Create(
		nameof(ExcludeFromGlobalToggle),
		typeof(bool),
		typeof(PrivacyGlassView),
		false
	);

	/// <summary>
	/// Gets or sets whether this view is ignored by <see cref="IPrivacyGlass.SetProtected"/>.
	/// </summary>
	public bool ExcludeFromGlobalToggle
	{
		get => (bool)GetValue(ExcludeFromGlobalToggleProperty);
		set => SetValue(ExcludeFromGlobalToggleProperty, value);
	}

	/// <summary>
	/// Identifies the obsolete <see cref="KeepScreenOn"/> bindable property.
	/// </summary>
	public static readonly BindableProperty KeepScreenOnProperty = BindableProperty.Create(
		"KeepScreenOn",
		typeof(bool),
		typeof(PrivacyGlassView),
		false,
		propertyChanged: OnKeepScreenOnChanged);

	/// <summary>
	/// Obsolete alias for <see cref="ExcludeFromGlobalToggle"/>.
	/// </summary>
	[Obsolete("Use ExcludeFromGlobalToggle. KeepScreenOn does not keep the device screen awake.")]
	public bool KeepScreenOn
	{
		get => ExcludeFromGlobalToggle;
		set => ExcludeFromGlobalToggle = value;
	}

	bool IPrivacyGlass.IsProtected => PrivacyGlass.Default.IsProtected;

	internal View Overlay => _overlay;

	internal bool ProtectionApplied => _protectionApplied;

	/// <summary>
	/// Initializes a new instance of the <see cref="PrivacyGlassView"/> class.
	/// </summary>
	public PrivacyGlassView()
	{
		_container = new PrivacyGlassSpecificGrid
		{
			IsClippedToBounds = true
		};

		_content = new ContentView
		{
			ZIndex = 1
		};

		_overlay = new ContentView
		{
			ZIndex = 2,
			InputTransparent = false,
			IsVisible = false
		};

		_fallbackCover = new BoxView
		{
			ZIndex = 3,
			Color = Colors.Black,
			InputTransparent = false,
			IsVisible = false
		};

		_container.Add(_content);
		_container.Add(_overlay);
		_container.Add(_fallbackCover);

		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
		HandlerChanged += OnHandlerChanged;
		HandlerChanging += OnHandlerChanging;
		_overlay.HandlerChanged += OnOverlayHandlerChanged;

		ApplyProtectionState();
	}

	/// <inheritdoc />
	protected override void OnChildAdded(Element child)
	{
		if (child is PrivacyGlassSpecificGrid)
		{
			base.OnChildAdded(child);
			return;
		}

		if (child is not View view)
			return;

		_reparentingContent = true;

		try
		{
			// The incoming view is already parented to this ContentView. Detach it
			// before hosting it in the internal presenter, otherwise MAUI drops it.
			if (ReferenceEquals(base.Content, view))
				base.Content = null;

			_content.Content = view;

			if (!ReferenceEquals(base.Content, _container))
				base.Content = _container;
		}
		finally
		{
			_reparentingContent = false;
		}
	}

	/// <inheritdoc />
	protected override void OnChildRemoved(Element child, int oldLogicalIndex)
	{
		if (_reparentingContent)
			return;

		// The hosted view is detached from this ContentView during reparenting.
		// Clearing presenter content here would drop the labels after inflation.
		if (child is PrivacyGlassSpecificGrid)
			_content.Content = null;

		base.OnChildRemoved(child, oldLogicalIndex);
	}

	void IPrivacyGlass.SetProtected(bool isProtected) => PrivacyGlass.Default.SetProtected(isProtected);

	/// <summary>
	/// Forwards to the application-wide <see cref="IPrivacyGlass.TogglePrivacyGlass"/> implementation.
	/// </summary>
	[Obsolete("Use IPrivacyGlass.SetProtected(bool). This member forwards to the application-wide service.")]
	public void TogglePrivacyGlass() => PrivacyGlass.Default.TogglePrivacyGlass();

	internal void SetProtectionApplied(bool applied)
	{
		_protectionApplied = applied;

		UpdateFallbackCover();
	}

	private static void OnIsProtectedChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((PrivacyGlassView)bindable).ApplyProtectionState();
	}

	private static void OnKeepScreenOnChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((PrivacyGlassView)bindable).ExcludeFromGlobalToggle = (bool)newValue;
	}

	private void OnLoaded(object? sender, EventArgs e) => RegisterIfPossible();

	private void OnUnloaded(object? sender, EventArgs e) => UnregisterIfPossible();

	private void OnHandlerChanged(object? sender, EventArgs e)
	{
		if (Handler is null)
			UnregisterIfPossible();
		else
			RegisterIfPossible();

		ApplyProtectionState();
	}

	private void OnHandlerChanging(object? sender, HandlerChangingEventArgs e)
	{
		if (e.NewHandler is null)
			UnregisterIfPossible();
	}

	private void OnOverlayHandlerChanged(object? sender, EventArgs e) => ApplyProtectionState();

	private void RegisterIfPossible()
	{
		if (PrivacyGlass.IsInitialized)
			PrivacyGlass.Registry.Register(this);
	}

	private void UnregisterIfPossible()
	{
		if (PrivacyGlass.IsInitialized)
			PrivacyGlass.Registry.Unregister(this);
	}

	private void ApplyProtectionState()
	{
		void Apply()
		{
			UpdateAccessibility();
			UpdateOverlayInteraction();

			if (Handler is PrivacyGlassViewHandler handler)
			{
				handler.UpdateProtection();
			}
			else
			{
				SetProtectionApplied(false);
			}

			UpdateFallbackCover();
		}

		if (MainThread.IsMainThread)
			Apply();
		else
			MainThread.BeginInvokeOnMainThread(Apply);
	}

	private void UpdateAccessibility()
	{
		AutomationProperties.SetExcludedWithChildren(_content, IsProtected);
		SemanticProperties.SetDescription(this, IsProtected ? "Protected content" : null);
		SemanticProperties.SetHint(this, IsProtected ? "Content is hidden" : null);
	}

	private void UpdateOverlayInteraction()
	{
		_overlay.IsVisible = IsProtected;
		_overlay.InputTransparent = !IsProtected;
		_fallbackCover.InputTransparent = !IsProtected;
	}

	private void UpdateFallbackCover()
	{
		_fallbackCover.IsVisible = IsProtected && !_protectionApplied;
	}
}