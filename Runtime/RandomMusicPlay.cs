using NUnit.Framework.Interfaces;
using UnityEngine;

namespace KszUtil
{
    public class RandomMusicPlay : MonoBehaviour
    {
        public AudioClip[] Clips;

        // Use this for initialization
        void Start()
        {
            var s = Clips.RandomAt();
            Utilities.AudioManager.Instance.PlayBGM(s, Clips.Length == 1); //1曲しかないのでループさせる
        }

        // Update is called once per frame
        void Update()
        {
            if (Utilities.AudioManager.Instance.AudioBgmPlayers == null) return;
            if (Utilities.AudioManager.Instance.AudioBgmPlayers.Source == null) return;
            if (Utilities.AudioManager.Instance.AudioBgmPlayers.Source.clip == null) return;
            if (Utilities.AudioManager.Instance.AudioBgmPlayers.Source.loop) return;
            if (Utilities.AudioManager.Instance.AudioBgmPlayers?.Source.time >= Utilities.AudioManager.Instance.AudioBgmPlayers.Source.clip.length - 3.0f)
            {
                var s = Clips.RandomAt(); //本当は今再生しているもの以外の曲を選ぶ
                Utilities.AudioManager.Instance.PlayBGM(s, false);
            }
        }
    }
}