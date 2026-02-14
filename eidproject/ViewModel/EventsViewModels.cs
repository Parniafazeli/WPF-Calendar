
using eidproject.Converters;
using eidproject.Data;
using eidproject.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace eidproject.ViewModel
{
    public class EventsViewModels : INotifyPropertyChanged
    {
        private readonly IEventsDataProvider _eventsDataProvider;
        
        public ObservableCollection<Events> Event { get; } = new();
        public ObservableCollection<ObservableCollection<Events>> FilterWeekdaysEvent { get; set; } = new ObservableCollection<ObservableCollection<Events>>() {
            new ObservableCollection<Events>(),
            new ObservableCollection<Events>(),
            new ObservableCollection<Events>(), 
            new ObservableCollection<Events>(), 
            new ObservableCollection<Events>(),
            new ObservableCollection<Events>(), 
            new ObservableCollection<Events>(),
        };
       
        private Events _selectedEvent;
        public Events SelectedEvent {
            get => _selectedEvent;
            set
            {
                _selectedEvent = value;
                if (value != null)
                {
                    NewEventTitle = value.Title;
                    NewDateTime = value.StartDateTimeUtc;
                    NewDurationMinutes = value.DurationMinutes; 
                }
                RaisePropertyChanged();


            }
        }

        public EventsViewModels(IEventsDataProvider eventsDataProvider)
        {
            _eventsDataProvider = eventsDataProvider;
            LoadEvents();

          
        }
        private void LoadEvents()
        {
            var events =  _eventsDataProvider.GetAll();
            if (events != null)
            {
                Event.Clear();
                foreach (var e in events)
                {
                    Event.Add(e);
                }
            }
        }
        private void SaveEvents()
        {
             _eventsDataProvider.SaveEvents(Event);
        }
        private List<Events> Sort(List<Events> eventsList)
        {
            for(int i = 0; i < eventsList.Count - 1; i++)
            {
                for(int j = i + 1; j < eventsList.Count; j++)
                {
                    if (eventsList[i].StartDateTimeUtc > eventsList[j].StartDateTimeUtc)
                    {
                        var temp = eventsList[i];
                        eventsList[i] = eventsList[j];
                        eventsList[j] = temp;
                    }

                            
                }
            }
            return eventsList;
        }
        
        public void SorteventsByDateTime()
        {
            for(int i = 0; i < FilterWeekdaysEvent.Count; i++)
            {
                var eventslist = FilterWeekdaysEvent[i].ToList();
                var sortedlist = Sort(eventslist);
                FilterWeekdaysEvent[i].Clear();
                foreach (var item in sortedlist)
                {
                    FilterWeekdaysEvent[i].Add(item);
                }
            }
        }

        private int _selectedWeekNumber;
        public int SelectedWeekNumber
        {
            get => _selectedWeekNumber;
            set
            {
                _selectedWeekNumber = value;
                RaisePropertyChanged();
                FilterWeek();
            }
        }

        private void FilterWeek()
        {
            foreach (var day in FilterWeekdaysEvent)
            {
                day.Clear();
            }
            
            foreach (var item in Event)
            {
                int numberofWeek = ISOWeek.GetWeekOfYear(item.StartDateTimeUtc);
                if (numberofWeek == SelectedWeekNumber)
                {
                    int Index = (int)item.StartDateTimeUtc.DayOfWeek;
                    FilterWeekdaysEvent[Index].Add(item);
                }
            }

            RaisePropertyChanged(nameof(FilterWeekdaysEvent));
            SorteventsByDateTime();
        }

        

        private int _newDurationMinutes;
        public int NewDurationMinutes
        {
            get => _newDurationMinutes;
            set
            {
                _newDurationMinutes = value;
                RaisePropertyChanged();
            }

                
        }



        private string _newEventTitle;
        public string? NewEventTitle
        {
            get => _newEventTitle;
            set
            {
                _newEventTitle = value;
                RaisePropertyChanged();
            }
        }
       
        private DateTime _selectedDate = DateTime.Now;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                SelectedWeekNumber = ISOWeek.GetWeekOfYear(value);
                RaisePropertyChanged();
                FilterWeek();

            }
        }
        

        
        private DateTime _newDateTime = DateTime.Now;
        public DateTime NewDateTime
        {
            get => _newDateTime;
            set
            {
                _newDateTime = value;
                RaisePropertyChanged();
            }
        }

        public void AddNewEvent()
        {            
                var newevent = new Events
                {
                    Id = Event.Count > 0 ? Event.Max(e => e.Id) + 1 : 1,
                    Title = NewEventTitle,
                    StartDateTimeUtc = NewDateTime,
                    DurationMinutes = NewDurationMinutes,
                };
                
                Event.Add(newevent);
                SaveEvents();
                FilterWeek();
        }




        public void DeleteEvent()
        {
           
            if (Event.Contains(SelectedEvent))
            {
                Event.Remove(SelectedEvent);
            }

            foreach (var day in FilterWeekdaysEvent)
            {
                 if (day.Contains(SelectedEvent))
                 {
                 day.Remove(SelectedEvent);
                 }
                
            }
            SaveEvents();

        }
        public void UpdateEvent()
        {
                   
                var previousevent = SelectedEvent;
                SelectedEvent.Title = NewEventTitle;
                SelectedEvent.StartDateTimeUtc = NewDateTime;
                SelectedEvent.DurationMinutes = NewDurationMinutes;
                            
                int newIndex = (int)SelectedEvent.StartDateTimeUtc.DayOfWeek;
                FilterWeekdaysEvent[newIndex].Add(SelectedEvent);
                foreach (var day in FilterWeekdaysEvent)
                { 
                    if (day.Contains(previousevent)) 
                    
                    {
                    day.Remove(previousevent); 
                    break;
                    }                   
                }
                SaveEvents();
                RaisePropertyChanged(nameof(FilterWeekdaysEvent));
                SorteventsByDateTime();
            
        }



        public event PropertyChangedEventHandler? PropertyChanged;

        public void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
