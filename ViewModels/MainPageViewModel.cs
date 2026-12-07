// <copyright file="MainPageViewModel.cs" company="Visual Software Systems Ltd.">Copyright (c) 2026 All rights reserved</copyright>
namespace Vssl.UnoKeyPressEventsDisabledIssue.ViewModels;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using Vssl.Samples.Framework.ViewModels;
using Vssl.Samples.FrameworkInterfaces;
using Vssl.UnoKeyPressEventsDisabledIssue.ViewModelInterfaces;

/// <summary>
/// The view model for the main page
/// </summary>
public partial class MainPageViewModel : UINotificationViewModelBase, IMainPageViewModel
{
    private const int DefaultTrackingfactor = 4;

    /// <summary>
    /// An index of active tracking movements
    /// </summary>
    private Dictionary<Direction, bool> tracking;

    /// <summary>
    /// A value indicating if tracking is active
    /// </summary>
    private bool trackingActive;

    private int trackingFactor = DefaultTrackingfactor;

    /// <summary>
    /// The current drawing area width
    /// </summary>
    private double drawingAreaWidth;

    /// <summary>
    /// The current drawing area height
    /// </summary>
    private double drawingAreaHeight;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainPageViewModel"/> class.
    /// </summary>
    /// <param name="uiDispatcher">The interface to the UI Dispatcher facade.</param>
    public MainPageViewModel(IDispatchOnUIThread uiDispatcher)
        : base(uiDispatcher)
    {
        this.tracking = new Dictionary<Direction, bool>();
        this.tracking.Add(Direction.Left, false);
        this.tracking.Add(Direction.Right, false);
        this.tracking.Add(Direction.Up, false);
        this.tracking.Add(Direction.Down, false);
    }

    /// <summary>
    /// Gets the X co-ordinate of the sprite
    /// </summary>
    public double SpriteX
    {
        get;
        private set;
    }

    /// <summary>
    /// Gets the Y co-ordinate of the sprite
    /// </summary>
    public double SpriteY
    {
        get;
        private set;
    }

    /// <summary>
    /// Activates or deactivates right movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    public void TrackRight(bool active)
    {
        this.UpdateTracking(active, Direction.Right);
    }

    /// <summary>
    /// Activates or deactivates left movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    public void TrackLeft(bool active)
    {
        this.UpdateTracking(active, Direction.Left);
    }

    /// <summary>
    /// Activates or deactivates upward movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    public void TrackUp(bool active)
    {
        this.UpdateTracking(active, Direction.Up);
    }

    /// <summary>
    /// Activates or deactivates downward movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    public void TrackDown(bool active)
    {
        this.UpdateTracking(active, Direction.Down);
    }

    /// <summary>
    /// Called when the page drawing surface size changes
    /// </summary>
    /// <param name="width">The page width</param>
    /// <param name="height">The page height</param>
    public void OnDrawingSurfaceSizeChanged(double width, double height)
    {
        this.drawingAreaWidth = width;
        this.drawingAreaHeight = height;

        var changedProperties = new List<string>();
        var newX = width / 2.0;
        var newY = height / 2.0;
        if (this.SpriteX == 0.0 || this.SpriteY == 0.0)
        {
            if (newX != this.SpriteX)
            {
                this.SpriteX = newX;
                changedProperties.Add(nameof(this.SpriteX));
            }

            if (newY != this.SpriteY)
            {
                this.SpriteY = newY;
                changedProperties.Add(nameof(this.SpriteY));
            }
        }

        if (changedProperties.Count > 0)
        {
            this.NotifyBulkPropertyChanges(changedProperties);
        }
    }

    /// <summary>
    /// The sprite moving loop
    /// </summary>
    public void MoveSprite()
    {
        var changedProperties = new List<string>();

        // Animate the sight
        double deltaX = 0;
        double deltaY = 0;

        if (this.tracking[Direction.Left] != this.tracking[Direction.Right])
        {
            deltaX = this.tracking[Direction.Left] ? -this.trackingFactor : this.trackingFactor;
        }

        if (this.tracking[Direction.Up] != this.tracking[Direction.Down])
        {
            deltaY = this.tracking[Direction.Up] ? -this.trackingFactor : this.trackingFactor;
        }

        double x = this.SpriteX + deltaX;
        double y = this.SpriteY + deltaY;

        if (x < 0)
        {
            x = 0;
        }
        else if (x > this.drawingAreaWidth)
        {
            x = this.drawingAreaWidth;
        }

        if (y < 0)
        {
            y = 0;
        }
        else if (y > this.drawingAreaHeight)
        {
            y = this.drawingAreaHeight;
        }

        this.SpriteX = x;
        this.SpriteY = y;

        changedProperties.Add(nameof(this.SpriteX));
        changedProperties.Add(nameof(this.SpriteY));

        if (changedProperties.Count > 0)
        {
            this.NotifyBulkPropertyChanges(changedProperties);
        }
    }

    /// <summary>
    /// Confirms whether the fire command can be executed
    /// </summary>
    /// <param name="parameter">An optional parameter</param>
    /// <returns>True if the command can be executed</returns>
    private bool CanFire(object? parameter)
    {
        return true;
    }

    /// <summary>
    /// Executes the fire command
    /// </summary>
    /// <param name="parameter">An optional parameter</param>
    /// <returns>An awaitable task</returns>
    [RelayCommand(CanExecute = nameof(CanFire))]
    private async Task Fire(object? parameter)
    {
    }

    /// <summary>
    /// Activates or deactivates movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    /// <param name="trackingDirection">The tracking direction to update</param>
    private void UpdateTracking(bool active, Direction trackingDirection)
    {
        this.tracking[trackingDirection] = active;
        if (active)
        {
            if (!this.trackingActive)
            {
                this.trackingActive = true;
            }
        }
        else
        {
            this.trackingActive = this.tracking.Values.Any(v => v);
        }
    }
}
