using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BianZhong : MonoBehaviour
{
    public GameObject soundWavePrefab;
    private bool playerInRange = false; // 玩家是否在触发范围内

    [Header("交互提示")]
    public GameObject interactPrompt; // 可选的提示图标

    [Header("自动生成声波")]
    public float autoWaveInterval = 1f;  // 自动生成声波间隔

    private bool _hasAmplifier = false;
    private Coroutine _autoWaveCoroutine;
    [Header("声音配置")]
    public AudioClip soundToPlay; // 要播放的声音剪辑
    public AudioSource audioSource; // AudioSource组件

    void Start()
    {
        // 初始化AudioSource组件
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !_hasAmplifier)
        {
            // 播放声音
            if (audioSource != null && soundToPlay != null)
            {
                audioSource.PlayOneShot(soundToPlay);
            }

            GameObject wave = Instantiate(soundWavePrefab, transform.position, Quaternion.identity);
            Destroy(wave, 1.8f);
        }

    }

    // 玩家进入触发区域
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            //Debug.Log("玩家进入范围");

            if (interactPrompt != null)
                interactPrompt.SetActive(true);
        }

        if (other.CompareTag("Amplifier"))
        {
            _hasAmplifier = true;
            _autoWaveCoroutine = StartCoroutine(AutoGenerateWaves());
        }
    }

    // 玩家离开触发区域
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            //Debug.Log("玩家离开范围");

            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }

        if (other.CompareTag("Amplifier"))
        {
            _hasAmplifier = false;
            if (_autoWaveCoroutine != null)
                StopCoroutine(_autoWaveCoroutine);
        }
    }

    IEnumerator AutoGenerateWaves()
    {
        while (_hasAmplifier)
        {
            GameObject wave = Instantiate(soundWavePrefab, transform.position, Quaternion.identity);
            audioSource.PlayOneShot(soundToPlay);
            Destroy(wave, 2f);
            yield return new WaitForSeconds(autoWaveInterval);
        }
    }
}
