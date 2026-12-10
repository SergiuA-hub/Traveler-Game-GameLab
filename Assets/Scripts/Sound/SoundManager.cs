
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class SoundManager : MonoBehaviour
{
    public bool backgroundMusicPlaying = false;
    [Header("Audio Sources")]
    public AudioSource introSoundSource;
    public AudioSource worldSfxEffect;
    public AudioSource weatherEffect;
    public AudioSource specialWeatherFfx;
    public AudioSource specialSoundsSource;
    public AudioSource settlementSoundSource;
    public AudioSource playerSoundSource;
    public AudioSource uiSoundSource;
    public AudioSource backgroundMusic;
    [Header("Intro")]
    public AudioClip introSoundClip;
    public AudioClip backgroundMusicClip;

    [Header("World Sounds")]
    public List<AudioClip> birdsEffect;
    public AudioClip fallBaseWind;

    [Header("Weather Sounds")]
    public AudioClip summerRain;
    public AudioClip fallRain;
    public AudioClip storm;
    public AudioClip thunder;
    public AudioClip blizzard;

    [Header("Settlements Sounds")]
    public AudioClip genericSettlementSound;

    [Header("Camp Sounds")]
    public AudioClip eatSound;
    public AudioClip drinkSound;
    public AudioClip sleepSound;

    [Header("Weather Settings")]
    [SerializeField] private float weatherFadeDuration = 3f;

    private Coroutine weatherFadeCoroutine;
    private float weatherNormalVolume;

    private bool fall = false;
    private bool winter = false;

    void Start()
    {
        fall = false;
        winter = false;

        weatherNormalVolume = weatherEffect.volume;

        if (!GameServices.Instance.internalTesting)
        {
            introSoundSource.clip = introSoundClip;
            introSoundSource.loop = false;
            introSoundSource.Play();
        }
        else
        {
            introSoundSource = null;
            
            if (backgroundMusicPlaying)
                startBackgroundMusic();
        }
    }

    public void playEatSound()
    {
        Debug.Log("Sound manager - Calling playEatSound.");
        playerSoundSource.clip = eatSound;
        playerSoundSource.loop = false;
        playerSoundSource.Play();
    }

    public void playDrinkSound()
    {
        Debug.Log("Sound manager - Calling playDrinkSound.");
        playerSoundSource.clip = drinkSound;
        playerSoundSource.loop = false;
        playerSoundSource.Play();
    }
    public void playSleepSound()
    {
        playerSoundSource.clip = sleepSound;
        playerSoundSource.loop = true;
        playerSoundSource.Play();
    }

    public void stopPlayerSounds()
    {
        Debug.Log("STOP PLAYER SOUND");
        playerSoundSource.Stop();
    }

    public void playSettlementSound()
    {
        settlementSoundSource.clip = genericSettlementSound;
        settlementSoundSource.loop = true;
        settlementSoundSource.Play();
    }

    public void stopSettlementSound()
    {
        settlementSoundSource.Stop();
    }

    public void summerSounds()
    {
        if (birdsEffect == null || birdsEffect.Count == 0)
            return;

        int randomIndex = Random.Range(0, birdsEffect.Count);

        AudioClip randomBird = birdsEffect[randomIndex];

        if (randomBird != null)
        {
            worldSfxEffect.Stop();
            worldSfxEffect.clip = randomBird;
            worldSfxEffect.loop = true;
            worldSfxEffect.Play();
        }
    }

    public void springSounds()
    {
        if (birdsEffect == null || birdsEffect.Count == 0)
            return;

        int randomIndex = Random.Range(0, birdsEffect.Count);

        AudioClip randomBird = birdsEffect[randomIndex];

        if (randomBird != null)
        {
            worldSfxEffect.Stop();
            worldSfxEffect.clip = randomBird;
            worldSfxEffect.loop = true;
            worldSfxEffect.Play();
        }
    }


    public void fallSounds()
    {
        fall = true;
        AudioClip windEffect = fallBaseWind;

        if (windEffect != null)
        {
            worldSfxEffect.Stop();
            worldSfxEffect.clip = windEffect;
            worldSfxEffect.loop = true;
            worldSfxEffect.Play();
        }
    }

    public void springRainEffect()
    {
        Debug.Log("SOUND EFFECT ON - SUMMER RAIN");

        // Cancel any ongoing fade
        StopWeatherFade();

        // If rain is already playing, fade back to normal volume
        if (weatherEffect.isPlaying && weatherEffect.clip == summerRain)
        {
            weatherFadeCoroutine = StartCoroutine(
                FadeWeather(weatherNormalVolume, weatherFadeDuration)
            );
            return;
        }

        weatherEffect.Stop();
        weatherEffect.clip = summerRain;
        weatherEffect.loop = true;
        weatherEffect.volume = 0f;
        weatherEffect.Play();

        weatherFadeCoroutine = StartCoroutine(
            FadeWeather(weatherNormalVolume, weatherFadeDuration)
        );
    }

    public void summerRainEffect()
    {
        Debug.Log("SOUND EFFECT ON - SUMMER RAIN");

        // Cancel any ongoing fade
        StopWeatherFade();

        // If rain is already playing, fade back to normal volume
        if (weatherEffect.isPlaying && weatherEffect.clip == summerRain)
        {
            weatherFadeCoroutine = StartCoroutine(
                FadeWeather(weatherNormalVolume, weatherFadeDuration)
            );
            return;
        }

        weatherEffect.Stop();
        weatherEffect.clip = summerRain;
        weatherEffect.loop = true;
        weatherEffect.volume = 0f;
        weatherEffect.Play();

        weatherFadeCoroutine = StartCoroutine(
            FadeWeather(weatherNormalVolume, weatherFadeDuration)
        );
    }
    public void fallRainEffect()
    {
        Debug.Log("SOUND EFFECT ON - FALL RAIN");

        // Cancel any ongoing fade
        StopWeatherFade();

        // If rain is already playing, fade back to normal volume
        if (weatherEffect.isPlaying && weatherEffect.clip == summerRain)
        {
            weatherFadeCoroutine = StartCoroutine(
                FadeWeather(weatherNormalVolume, weatherFadeDuration)
            );
            return;
        }

        weatherEffect.Stop();
        weatherEffect.clip = fallRain;
        weatherEffect.loop = true;
        weatherEffect.volume = 0f;
        weatherEffect.Play();

        weatherFadeCoroutine = StartCoroutine(
            FadeWeather(weatherNormalVolume, weatherFadeDuration)
        );
    }
    public void fallStormEffect()
    {
        Debug.Log("SOUND EFFECT ON - FALL SORM");

        // Cancel any ongoing fade
        StopWeatherFade();

        // If rain is already playing, fade back to normal volume
        if (weatherEffect.isPlaying && weatherEffect.clip == summerRain)
        {
            weatherFadeCoroutine = StartCoroutine(
                FadeWeather(weatherNormalVolume, weatherFadeDuration)
            );
            return;
        }

        weatherEffect.Stop();
        weatherEffect.clip = storm;
        weatherEffect.loop = true;
        weatherEffect.volume = 0f;
        weatherEffect.Play();

        weatherFadeCoroutine = StartCoroutine(
            FadeWeather(weatherNormalVolume, weatherFadeDuration)
        );
    }

    public void fallThunderEffect()
    {
        specialWeatherFfx.clip = thunder;
        specialWeatherFfx.loop = false;
        specialWeatherFfx.Play();
    }

    public void winterSounds()
    {
        worldSfxEffect.Stop();
        weatherEffect.Stop();
        specialWeatherFfx.Stop();
    }

    public void winterBlizzardEffect()
    {
        Debug.Log("SOUND EFFECT ON - Winter Blizzard");

        // Cancel any ongoing fade
        StopWeatherFade();

        // If rain is already playing, fade back to normal volume
        if (weatherEffect.isPlaying && weatherEffect.clip == summerRain)
        {
            weatherFadeCoroutine = StartCoroutine(
                FadeWeather(weatherNormalVolume, weatherFadeDuration)
            );
            return;
        }

        weatherEffect.Stop();
        weatherEffect.clip = blizzard;
        weatherEffect.loop = true;
        weatherEffect.volume = 0f;
        weatherEffect.Play();

        weatherFadeCoroutine = StartCoroutine(
            FadeWeather(weatherNormalVolume, weatherFadeDuration)
        );
    }

    public void stopWeatherEffect()
    {
        if (!weatherEffect.isPlaying)
            return;

        StopWeatherFade();

        weatherFadeCoroutine = StartCoroutine(
            FadeWeather(0f, weatherFadeDuration, true)
        );
    }

    private void StopWeatherFade()
    {
        if (weatherFadeCoroutine != null)
        {
            StopCoroutine(weatherFadeCoroutine);
            weatherFadeCoroutine = null;
        }
    }

    private IEnumerator FadeWeather(
        float targetVolume,
        float duration,
        bool stopAfter = false)
    {
        float startVolume = weatherEffect.volume;
        float elapsed = 0f;

        if (duration <= 0f)
        {
            weatherEffect.volume = targetVolume;
        }
        else
        {
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                float progress = Mathf.Clamp01(elapsed / duration);

                weatherEffect.volume = Mathf.Lerp(
                    startVolume,
                    targetVolume,
                    progress
                );

                yield return null;
            }

            weatherEffect.volume = targetVolume;
        }

        if (stopAfter)
        {
            weatherEffect.Stop();
            weatherEffect.volume = weatherNormalVolume;
        }

        weatherFadeCoroutine = null;
    }

    public void triggerSound(AudioClip clip)
    {
        specialSoundsSource.clip = clip;
        specialSoundsSource.loop = false;
        specialSoundsSource.Play();
    }

    public void playSound(AudioClip clip, AudioSource source)
    {
        source.clip = clip;
        source.loop = false;
        source.Play();
    }

    public void stopSound(AudioSource source)
    {
        source.Stop();
    }

    public void UISound(AudioClip clip)
    {
        uiSoundSource.clip = clip;
        uiSoundSource.loop = false;
        uiSoundSource.Play();
    }

    public void Update()
    {        
        if (Keyboard.current != null &&
            Keyboard.current.rightAltKey.wasPressedThisFrame)
        {
            backgroundMusicPlaying = !backgroundMusicPlaying;
            backgroundMusic.Stop();
            if(backgroundMusicPlaying)
                startBackgroundMusic();
        }
        if (introSoundSource == null)
            return;

        GameServices.Instance.player.Root();

        if (introSoundSource.time >= introSoundSource.clip.length - 0.1f)
        {
            introSoundSource = null;
            //GameServices.Instance.player.UnRoot();

            if(backgroundMusicPlaying)
                startBackgroundMusic();
        }
    }

    public void startBackgroundMusic()
    {
        if (backgroundMusic != null && backgroundMusicClip != null)
        {
            backgroundMusic.clip = backgroundMusicClip;
            backgroundMusic.loop = true;
            backgroundMusic.Play();
        }

        
    }

    public void skipIntro()
    {
        if (introSoundSource == null)
            return;

        introSoundSource.Stop();
        introSoundSource = null;

        //GameServices.Instance.player.UnRoot();

        if (backgroundMusicPlaying)
            startBackgroundMusic();
    }
}
