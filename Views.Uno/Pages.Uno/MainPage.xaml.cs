// <copyright file="MainPage.xaml.cs" company="Visual Software Systems Ltd.">Copyright (c) 2016, 2024 All rights reserved</copyright>
namespace Vssl.UnoKeyPressEventsDisabledIssue;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Vssl.Samples.Framework;
using Vssl.Samples.FrameworkInterfaces;
using Vssl.UnoKeyPressEventsDisabledIssue.ViewInterfaces;
using Vssl.UnoKeyPressEventsDisabledIssue.ViewModelInterfaces;
using Windows.System;

/// <summary>
/// The code behind the main page.
/// </summary>
public sealed partial class MainPage : Page, IMainPage
{
    /// <summary>
    /// A value indicating whether the page has been loaded
    /// </summary>
    private bool isloaded;

    private double drawingSurfaceHeight;

    private double drawingSurfaceWidth;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainPage"/> class.
    /// </summary>
    public MainPage()
    {
        this.InitializeComponent();

        var uiDispatcher = DependencyHelper.Resolve<IDispatchOnUIThread>();
        this.DataContext = DependencyHelper.Resolve<IMainPageViewModel>();

        this.Loaded += (s, e) =>
        {
            uiDispatcher.Initialize();
            if (this.drawingSurfaceWidth > 0 && this.drawingSurfaceHeight > 0)
            {
                this.VM?.OnDrawingSurfaceSizeChanged(this.drawingSurfaceWidth, this.drawingSurfaceHeight);
            }

            this.KeyDown += this.Page_KeyDown;
            this.KeyUp += this.Page_KeyUp;
            this.Focus(FocusState.Keyboard);

            this.isloaded = true;
        };
        CompositionTarget.Rendering += this.GameLoop;
    }

    /// <summary>
    /// Gets the interface to the view model for compile time binding
    /// </summary>
    public IMainPageViewModel? VM => this.DataContext as IMainPageViewModel;

    /// <summary>
    /// Event handler for key down
    /// </summary>
    /// <param name="sender">The sender</param>
    /// <param name="e">The event args</param>
    private void Page_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        e.Handled = true;
        switch (e.Key)
        {
            case VirtualKey.Right:
                this.VM?.TrackRight(true);
                break;
            case VirtualKey.Left:
                this.VM?.TrackLeft(true);
                break;
            case VirtualKey.Up:
                this.VM?.TrackUp(true);
                break;
            case VirtualKey.Down:
                this.VM?.TrackDown(true);
                break;

            case VirtualKey.Space:
            case VirtualKey.F:
                if (this.VM != null)
                {
                    if (this.VM.FireCommand.CanExecute(null))
                    {
                        this.VM.FireCommand.ExecuteAsync(null/*this.snake.Data*/);
                    }
                }

                break;
        }
    }

    /// <summary>
    /// Event handler for key up
    /// </summary>
    /// <param name="sender">The sender</param>
    /// <param name="e">The event args</param>
    private void Page_KeyUp(object sender, KeyRoutedEventArgs e)
    {
        e.Handled = true;
        switch (e.Key)
        {
            case Windows.System.VirtualKey.Right:
                this.VM?.TrackRight(false);
                break;
            case Windows.System.VirtualKey.Left:
                this.VM?.TrackLeft(false);
                break;
            case Windows.System.VirtualKey.Up:
                this.VM?.TrackUp(false);
                break;
            case Windows.System.VirtualKey.Down:
                this.VM?.TrackDown(false);
                break;
        }
    }

    /// <summary>
    /// The main game loop
    /// </summary>
    /// <param name="sender">The sender</param>
    /// <param name="e">The event args</param>
    private void GameLoop(object? sender, object e)
    {
        if (this.VM != null)
        {
            this.VM.MoveSprite();
        }
    }

    /// <summary>
    /// The event handler called when the page size changes
    /// </summary>
    /// <param name="sender">The sender</param>
    /// <param name="e">The event args</param>
    private void OnDrawingSurfaceSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.NewSize.Width > 0 && e.NewSize.Height > 0)
        {
            this.drawingSurfaceHeight = e.NewSize.Height;
            this.drawingSurfaceWidth = e.NewSize.Width;
            if (this.isloaded && this.VM != null)
            {
                this.VM.OnDrawingSurfaceSizeChanged(this.drawingSurfaceWidth, this.drawingSurfaceHeight);
            }
        }
    }

    private void Button_Tapped(object sender, TappedRoutedEventArgs e)
    {
        this.Focus(FocusState.Keyboard);
    }
}
