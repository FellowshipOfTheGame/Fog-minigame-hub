using System;
using Minigames.ChuvaDePalavras;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class OnWord : MonoBehaviour
{
    public Transform limiteInferior;
    public RectTransform rt;
    public TMP_Text text;
    private ChuvaDePalavrasMinigame _minigame;
    private bool _isRelated;
    private float _velocidade;

    public void Initialize(ChuvaDePalavrasMinigame minigame, bool isRelated, Transform limite, float velocidade, string word)
    {
        _minigame = minigame;
        _isRelated = isRelated;
        limiteInferior = limite;
        _velocidade = velocidade;
        text.text = word;
    }

    private void Update()
    {
        if (transform.position.y < limiteInferior.position.y)
        {
            Destroy(gameObject);

            if (_isRelated)
            {
                _minigame.Lose();
            }
        }
        
        rt.anchoredPosition += Vector2.down * (_velocidade * Time.deltaTime);
    }

    public void OnClick()
    {
        if (!_isRelated)
        {
            _minigame.Lose();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
