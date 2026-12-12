    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class MusicPlayer1 : MonoBehaviour
    {
        public AudioSource music_player1;
        public AudioClip first;
        public AudioClip cycle;
    // Start is called before the first frame update
    void Start()
    {
        music_player1 = GetComponent<AudioSource>();
        music_player1.loop = false;
        music_player1.clip = first;
        music_player1.Play();
    }
    // Update is called once per frame
    void Update()
    {
        if(!music_player1.isPlaying)
        {
            music_player1.clip = cycle;
            music_player1.loop = true;
            music_player1.Play();
        }
    }
