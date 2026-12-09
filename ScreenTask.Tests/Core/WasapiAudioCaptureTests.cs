using System;
using System.Linq;
using NAudio.CoreAudioApi;
using ScreenTask.Core.Audio;
using Xunit;

namespace ScreenTask.Tests.Core
{
    public class WasapiAudioCaptureTests
    {
        [Fact]
        public void GetAudioDevices_ListsOnlyInputDevicesWithDefaultMicrophone()
        {
            var devices = WasapiAudioCaptureService.GetAudioDevices();

            Assert.NotNull(devices);
            Assert.NotEmpty(devices);

            // Verify default microphone (input) is always listed first
            var defaultMic = devices[0];
            Assert.True(defaultMic.IsInput);
            Assert.Null(defaultMic.Id);
            Assert.Contains("Microphone", defaultMic.Name);

            // Output devices (speaker loopback) must not be offered
            Assert.All(devices, d => Assert.True(d.IsInput));
        }

        [Fact]
        public void Service_InitialState_IsNotRunningAndZeroLevel()
        {
            using var service = new WasapiAudioCaptureService();
            Assert.False(service.IsRunning);
            Assert.Null(service.CurrentDevice);
            Assert.Equal(0f, service.CurrentPeakLevel);
        }

        [Fact]
        public void AudioDeviceDescriptor_Properties_SetCorrectly()
        {
            var desc = new AudioDeviceDescriptor("test-id", "Test Mic", true, null);
            Assert.Equal("test-id", desc.Id);
            Assert.Equal("Test Mic", desc.Name);
            Assert.True(desc.IsInput);
            Assert.Null(desc.Device);
        }

        [Fact]
        public void Service_StartAndStop_ExecutesCleanlyWithoutHanging()
        {
            using var service = new WasapiAudioCaptureService();
            service.Start(null, isInput: true);
            System.Threading.Thread.Sleep(50);
            service.Stop();
            Assert.False(service.IsRunning);
        }
    }
}
