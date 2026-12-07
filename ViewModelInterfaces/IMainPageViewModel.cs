// <copyright file="IMainPageViewModel.cs" company="Visual Software Systems Ltd.">Copyright (c) 2026 All rights reserved</copyright>
namespace Vssl.UnoKeyPressEventsDisabledIssue.ViewModelInterfaces;

using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.Input;
using Vssl.Samples.FrameworkInterfaces;

/// <summary>
/// The view model for the main page
/// </summary>
public interface IMainPageViewModel : IUINotificationViewModelBase
{
    /// <summary>
    /// Gets the command that fires a shot
    /// </summary>
    IAsyncRelayCommand<object?> FireCommand { get; }

    /// <summary>
    /// Gets the X co-ordinate of the sprite
    /// </summary>
    double SpriteX { get; }

    /// <summary>
    /// Gets the Y co-ordinate of the sprite
    /// </summary>
    double SpriteY { get; }

    /// <summary>
    /// Activates or deactivates right movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    void TrackRight(bool active);

    /// <summary>
    /// Activates or deactivates left movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    void TrackLeft(bool active);

    /// <summary>
    /// Activates or deactivates upward movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    void TrackUp(bool active);

    /// <summary>
    /// Activates or deactivates downward movement of the sight
    /// </summary>
    /// <param name="active">Continues to track if true</param>
    void TrackDown(bool active);

    /// <summary>
    /// Called when the page drawing surface size changes
    /// </summary>
    /// <param name="width">The page width</param>
    /// <param name="height">The page height</param>
    void OnDrawingSurfaceSizeChanged(double width, double height);

    /// <summary>
    /// The sprite moving loop
    /// </summary>
    void MoveSprite();
}
