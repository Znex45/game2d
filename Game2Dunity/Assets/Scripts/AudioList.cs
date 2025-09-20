using UnityEngine;
using System.Collections.Generic;


public class AudioList : MonoBehaviour
{
    public List<AudioClip> listClips = new List<AudioClip>();
    public AudioSource audioSource;

    [SerializeField] private bool loopPlayList = true;
    private int currentindex = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayNext()
    {
        if (listClips == null || listClips.Count == 0 || audioSource == null)
            return;

        currentindex++;
        if (currentindex >= listClips.Count)
        {
            if (loopPlayList == true)
            {
                currentindex = 0;
            }
            else
            {
                currentindex = listClips.Count - 1;
                return;
            }
        }

        audioSource.Stop();
        audioSource.clip = listClips[currentindex];
        audioSource.Play();
    }
}
