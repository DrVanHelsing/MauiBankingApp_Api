using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Maui.Devices;

namespace MauiBankingExercise.Configurations
{
    public class ApplicationSettings
    {
        public string ServiceUrl { get; set; }

        public ApplicationSettings()
        {
            var serverName = "localhost";
#if DEBUG
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                serverName = "10.0.2.2"; // Android emulator localhost
            }
#endif
            var port = 5224; // Updated to match the actual API port from logs
            ServiceUrl = $"http://{serverName}:{port}";
        }
    }
}
