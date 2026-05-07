using UnityEngine;

namespace MistikKiraathane.Save
{
    /// <summary>
    /// Minimal save manager for MVP. Tracks run seed for reproducibility.
    /// Full save/load deferred to future iterations.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public void SaveRunSeed(int seed)
        {
            PlayerPrefs.SetInt("LastRunSeed", seed);
            PlayerPrefs.Save();
        }

        public int LoadLastRunSeed()
        {
            return PlayerPrefs.GetInt("LastRunSeed", 0);
        }

        public void ClearSave()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
