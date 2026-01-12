using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SimpleVectorGraphicViewer.ViewModel
{
    /// <summary>
    /// Base class for all viewmodels.-INotifyPropertyChanged implementation for binding.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises PropertyChanged event to notify bindings.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Check if the value is changed actualy, if yes, trigger OnPropertyChanged
        /// </summary>
        /// <returns>true for changed property, otherwise false.</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;    
        }
    }
}
