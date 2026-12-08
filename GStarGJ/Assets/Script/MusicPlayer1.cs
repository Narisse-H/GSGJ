    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class MusicPlayer1 : MonoBehaviour
    {
        public AudioSource music_player1;
        public AudioClip background_music;
        public AudioClip game_music;
        private bool waiting;
    void OnMouseDown()
    {
        if(game_music!=null && !waiting)
        {
            music_player1.clip = game_music;
            music_player1.Play();
            waiting = true;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        music_player1 = GetComponent<AudioSource>();
        music_player1.loop = true;
        waiting = false;
        if(background_music != null)
        {
            music_player1.clip = background_music;
            music_player1.Play();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    }
