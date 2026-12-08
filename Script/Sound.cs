using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEditor.PlayerSettings;

public class Sound:MonoBehaviour
{
    AudioSource audioSource;

    [Header("Zombie Clip")]
    public AudioClip ZombieSpawn;
    public AudioClip ZombieSpawn2;
    public AudioClip ZombieWork;
    public AudioClip ZombieWork2;
    public AudioClip ZombieAttack;
    public AudioClip ZombieAttack2;
    public AudioClip ZombieDeath;
    public AudioClip ZombieItem;
    public AudioClip ZombieDamage;

    [Header("Player Clip")]
    public AudioClip PlayerSpawn;
    public AudioClip PlayerDie;
    public AudioClip PlayerSkillUp;
    public AudioClip PlayerSkillDown;
    public AudioClip PlayerShooting;
    public AudioClip PlayerItemGet;
    public AudioClip PlayerWork;
    public AudioClip PlayerDamage;

    [Header("Friendly Clip")]
    public AudioClip FriendlySpawn;
    public AudioClip FriendlyDie;
    public AudioClip FriendlyWork;
    public AudioClip FriendlyShooting;

    [Header("Etc Clip")]
    public AudioClip Explosion;

    int RandomNumber;
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Zombie_Spawn()
    {
        if (audioSource == null) 
            return;

        RandomNumber = Random.Range(0, 2);

        switch (RandomNumber)
        {
            case 0:
                audioSource.clip = ZombieSpawn;
                audioSource.loop = false;
                audioSource.Play();
            break;

            case 1:
                audioSource.clip = ZombieSpawn2;
                audioSource.loop = false;
                audioSource.Play();
                break;
        }
    }

    public void Zombie_Work()
    {
        if (audioSource == null) 
            return;

        if (audioSource.isPlaying)
            return;

        RandomNumber = Random.Range(0, 10);

        switch (RandomNumber)
        {
            case 0:
                audioSource.clip = ZombieWork;
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.loop = false;
                audioSource.Play();
                break;

            case 1:
                audioSource.clip = ZombieWork2;
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.loop = false;
                audioSource.Play();
                break;

            case 2:
                audioSource.Stop();
                break;
           
            default:
                audioSource.Stop();
                break;

        }
                
    }

    public void Zombie_Attack()
    {
        if (audioSource == null) 
            return;

        if (audioSource.isPlaying)
            return;

        RandomNumber = Random.Range(0, 3);

        switch (RandomNumber)
        {
            case 0:
                audioSource.clip = ZombieAttack;
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.loop = false;
                audioSource.Play();
                break;

            case 1:
                audioSource.clip = ZombieAttack2;
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.loop = false;
                audioSource.Play();
                break;

            default:
                audioSource.Stop();
                break;

        }
        

    }

    public void Zombie_Death()
    {
        if (audioSource == null)
            return;

        audioSource.Stop();
        audioSource.clip = ZombieDeath;
        audioSource.loop = false;
        audioSource.volume = 1.0f;
        audioSource.Play();
    }


    public void Zombie_Item(Vector3 _pos)
    {
        if (audioSource == null) 
            return;

        audioSource.loop = false;
        AudioSource.PlayClipAtPoint(ZombieItem, _pos, 2.0f);
  
    }

    public void Zombie_Damage()
    {
        if (audioSource == null)
            return;

        audioSource.clip = ZombieDamage;
        audioSource.loop = false;
        audioSource.Play();
    }


    public void Player_Spawn()
    {
        if (audioSource == null)
            return;

        audioSource.clip = PlayerSpawn;
        audioSource.loop = false;
        audioSource.Play();
    }

    public void Player_Shooting()
    {
        if (audioSource == null)
            return;

        if (audioSource.isPlaying)
            return;

        audioSource.PlayOneShot(PlayerShooting);
    }

    public void Player_Work()
    {
        if (audioSource == null)
            return;

        if (audioSource.isPlaying)
            return;

        audioSource.PlayOneShot(PlayerWork);
    }


    public void Player_SkillUp()
    {
        if (audioSource == null)
            return;

        audioSource.clip = PlayerSkillUp;
        audioSource.loop = false;
        audioSource.volume = 1.0f;
        audioSource.Play();
    }

    public void Player_SkillDown()
    {
        if (audioSource == null)
            return;

        audioSource.clip = PlayerSkillDown;
        audioSource.loop = false;
        audioSource.volume = 1.0f;
        audioSource.Play();
    }

    public void Player_ItemGet()
    {
        if (audioSource == null)
            return;

        audioSource.clip = PlayerItemGet;
        audioSource.loop = false;
        audioSource.volume = 1.0f;
        audioSource.Play();
    }

    public void Player_Die()
    {
        if (audioSource == null)
            return;

        audioSource.clip = PlayerDie;
        audioSource.loop = false;
        audioSource.volume = 1.0f;
        audioSource.Play();
    }

    public void Player_Damage()
    {
        if (audioSource == null)
            return;

        audioSource.clip = PlayerDamage;
        audioSource.loop = false;
        audioSource.Play();
    }

    public void Friendly_Spawn()
    {
        if (audioSource == null)
            return;

        audioSource.clip = FriendlySpawn;
        audioSource.loop = false;
        audioSource.Play();
    }

    public void Friendly_Work()
    {
        if (audioSource == null)
            return;

        if (audioSource.isPlaying)
            return;

        audioSource.PlayOneShot(FriendlyWork);
    }

    public void Friendly_Die()
    {
        if (audioSource == null)
            return;

        audioSource.clip = FriendlyDie;
        audioSource.loop = false;
        audioSource.volume = 1.0f;
        audioSource.Play();
    }

    public void Friendly_Shooting()
    {
        if (audioSource == null)
            return;

        if (audioSource.isPlaying)
            return;

        audioSource.volume = 0.4f;
        audioSource.PlayOneShot(FriendlyShooting);
    }

    public void Etc_Explosion()
    {
        if (audioSource == null)
            return;

        audioSource.clip = Explosion;
        audioSource.loop = false;
        audioSource.Play();
    }

}
