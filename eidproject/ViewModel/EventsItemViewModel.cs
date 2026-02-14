using eidproject.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace eidproject.ViewModel
{
    public class EventsItemViewModel : INotifyPropertyChanged
    {
       
        private readonly Events _model;


        public EventsItemViewModel(Events model)
        {
            _model = model;
        }


        public int Id => _model.Id;
        public string? Title
        {
            get => _model.Title;
            set
            {
                _model.Title = value;
                RaisePropertyChanged();

            }
        }
        public DateTime StartDateTime
        {
            get => _model.StartDateTimeUtc;
            set
            {
                _model.StartDateTimeUtc = value;
                RaisePropertyChanged();

            }
        }

        public int DurationMinutes
        {
            get => _model.DurationMinutes;
            set
            {
                _model.DurationMinutes = value;
                RaisePropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
    
