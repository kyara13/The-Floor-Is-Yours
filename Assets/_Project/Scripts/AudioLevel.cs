using System;

namespace SpaceProgram
{
    /// <summary>Measures how loud a recording is. It has no Unity code, so it is easy to test.</summary>
    public static class AudioLevel
    {
        /// <summary>Below this peak (0 to 1) we treat the recording as silence. First guess, adjust after testing.</summary>
        public const float SilencePeak = 0.01f;

        /// <summary>Returns the loudest sample, from 0 (silence) to 1 (maximum).</summary>
        public static float Peak(float[] samples)
        {
            float peak = 0f;
            float value = 0f;

            for (int i = 0; i < samples.Length; i++)
            {
                value = Math.Abs(samples[i]);
                peak = Math.Max(peak, value);
            }

            return peak;
        }

        public static bool HasSound(float[] samples)
        {
            float peak = Peak(samples);

            return peak >= SilencePeak;
        }
    }
}
