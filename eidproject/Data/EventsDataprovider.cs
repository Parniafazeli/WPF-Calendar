using eidproject.Models;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using System.Xml;
using Newtonsoft.Json;
using System.Diagnostics;

namespace eidproject.Data
{

    public interface IEventsDataProvider
    {
        IEnumerable<Events> GetAll();
        void SaveEvents(IEnumerable<Events> events);
    }
    public class EventsDataProvider : IEventsDataProvider
    {
        private const string DataFilePath = "events.json";

        public IEnumerable<Events> GetAll()
        {
            
            if (!File.Exists(DataFilePath))
            {
                return new List<Events>();
            }            

            string json = File.ReadAllText(DataFilePath);
            return JsonConvert.DeserializeObject<List<Events>>(json) ?? new List<Events>();


        }
        public void SaveEvents(IEnumerable<Events> events)
        {
            string json = JsonConvert.SerializeObject(events, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(DataFilePath, json);

        }
    }
}
