// <copyright file="BindableBase.cs" company="Visual Software Systems Ltd.">Copyright (c) 2013 All rights reserved</copyright>

namespace Vssl.Samples.Framework.ViewModels;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vssl.Samples.FrameworkInterfaces;

/// <summary>
/// Implementation of <see cref="INotifyPropertyChanged"/> to simplify models.
/// </summary>
public abstract partial class BindableBase : ObservableObject, IBindableBase
{
    #region [ Properties ]

    /// <summary>
    /// Gets a value indicating whether the model has been disposed (abstract)
    /// </summary>
    public abstract bool IsDisposed
    {
        get;
    }

    #endregion

    #region [ Public Methods ]

    /// <summary>
    /// A public interface to OnPropertyChanged
    /// </summary>
    /// <param name="propertyName">The property name</param>
    public virtual void NotifyPropertyChanged(string? propertyName)
    {
        this.OnPropertyChanged(propertyName);
    }

    /// <summary>
    /// A public interface to OnPropertyChanged
    /// </summary>
    /// <param name="propertyNames">The property names</param>
    public virtual void NotifyBulkPropertyChanges(List<string> propertyNames)
    {
        foreach (var name in propertyNames)
        {
            this.OnPropertyChanged(name);
        }
    }

    #endregion

    #region [ Protected Methods ]

    #endregion
}
