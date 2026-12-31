using System.Collections;
using UnityEngine;
using UnityEngine.Android;

namespace SpaceProgram
{
    /// <summary>
    /// Answers one question: does the PICO emulator pass the PC microphone to the app?
    /// It asks for permission, records 5 seconds, says whether there was sound, and plays it back.
    /// Every message is shown in the scene and written to the log with the tag [MicTest].
    /// </summary>
    [RequireComponent(typeof(TextMesh))]
    [RequireComponent(typeof(AudioSource))]
    public class MicrophoneTest : MonoBehaviour
    {
        private const int RecordSeconds = 5;
        private const int PreferredRate = 16000;
        private const float PermissionWaitSeconds = 30f;

        private TextMesh display;
        private AudioSource speaker;

        private void Awake()
        {
            display = GetComponent<TextMesh>();
            speaker = GetComponent<AudioSource>();
        }

        private IEnumerator Start()
        {
            bool allowed = false;
            bool hasDevice = false;

            yield return AskPermission();

            allowed = Permission.HasUserAuthorizedPermission(Permission.Microphone);
            hasDevice = Microphone.devices.Length > 0;

            if (!allowed)
            {
                Show("NO PERMISSION: allow the microphone and open the app again.");
            }

            if (allowed && !hasDevice)
            {
                Show("NO MICROPHONE: the emulator does not offer any microphone.");
            }

            if (allowed && hasDevice)
            {
                yield return RecordAndReport();
            }
        }

        private IEnumerator AskPermission()
        {
            float deadline = Time.realtimeSinceStartup + PermissionWaitSeconds;

            Show("Please allow the microphone.");

            if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
            {
                Permission.RequestUserPermission(Permission.Microphone);
            }

            yield return new WaitUntil(() =>
                Permission.HasUserAuthorizedPermission(Permission.Microphone)
                || Time.realtimeSinceStartup > deadline);
        }

        private IEnumerator RecordAndReport()
        {
            string device = Microphone.devices[0];
            int rate = ChooseRate(device);
            AudioClip clip = Microphone.Start(device, false, RecordSeconds, rate);

            Show("SPEAK NOW: recording for " + RecordSeconds + " seconds...");
            yield return new WaitForSecondsRealtime(RecordSeconds + 0.5f);
            Microphone.End(device);

            if (clip == null)
            {
                Show("FAILED: the microphone exists but could not start recording.");
            }

            if (clip != null)
            {
                Report(clip, device);
            }
        }

        private void Report(AudioClip clip, string device)
        {
            float[] samples = new float[clip.samples * clip.channels];
            float peak = 0f;
            string result = "SILENCE: the microphone opens, but no sound arrives.";

            clip.GetData(samples, 0);
            peak = AudioLevel.Peak(samples);

            if (AudioLevel.HasSound(samples))
            {
                result = "IT WORKS: sound arrives. You should hear your voice now.";
            }

            Show(result + "\nDevice: " + device + "\nPeak: " + peak.ToString("0.000"));
            speaker.PlayOneShot(clip);
        }

        /// <summary>Uses 16 kHz when the device allows it, or the closest rate it supports.</summary>
        private static int ChooseRate(string device)
        {
            int minimum = 0;
            int maximum = 0;
            int rate = PreferredRate;

            Microphone.GetDeviceCaps(device, out minimum, out maximum);

            // When both limits are 0, the device accepts any rate.
            if (maximum > 0)
            {
                rate = Mathf.Clamp(PreferredRate, minimum, maximum);
            }

            return rate;
        }

        private void Show(string message)
        {
            display.text = message;
            Debug.Log("[MicTest] " + message);
        }
    }
}
