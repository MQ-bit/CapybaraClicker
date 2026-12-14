using System;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 입력칸의 도감 번호나 영문 이름으로 PokéAPI에서 포켓몬을 찾아 정면 그림, 번호, 이름, 키를 보여 주는 UI 클래스.
public class UI_PokemonSearch : MonoBehaviour
{
    private const string PokemonApiUrl = "https://pokeapi.co/api/v2/pokemon/";

    [SerializeField] private TMP_InputField _searchInput;
    [SerializeField] private Button _searchButton;
    [SerializeField] private RawImage _spriteImage;
    [SerializeField] private TextMeshProUGUI _infoText;

    private void Start()
    {
        // 처음에는 그림과 글을 비워 둔다.
        ShowSprite(null);
        _infoText.text = string.Empty;

        // 검색 버튼 클릭을 받을 함수를 연결한다.
        _searchButton.onClick.AddListener(OnSearchButtonClicked);
    }

    private void OnDestroy()
    {
        // 받아 온 그림 텍스처는 장면이 바뀌어도 저절로 지워지지 않으므로 직접 지운다.
        DestroySpriteTexture();
    }

    // onClick은 void 함수만 받으므로 async void는 이 버튼 입구에서만 쓴다.
    private async void OnSearchButtonClicked()
    {
        // PokéAPI는 소문자 영문 이름만 찾으므로 앞뒤 공백을 빼고 소문자로 바꾼다.
        string query = _searchInput.text.Trim().ToLowerInvariant();

        // 입력값이 주소 경로를 바꾸지 못하도록 영문 소문자, 숫자, -만 받는다.
        if (!Regex.IsMatch(query, "^[a-z0-9-]+$"))
        {
            _infoText.text = "도감 번호나 영문 이름을 입력하세요.";
            return;
        }

        // 기다리는 동안 버튼을 막아, 늦게 온 이전 결과가 새 결과를 덮지 않게 한다.
        _searchButton.interactable = false;
        _infoText.text = "찾는 중...";

        try
        {
            // 포켓몬 정보 JSON을 받아 객체로 바꾼다.
            PokemonDTO pokemon = await GetPokemonAsync(query);

            // 정면 그림이 없는 포켓몬도 있으므로, 주소가 있을 때만 받아 띄운다.
            string spriteUrl = pokemon.sprites?.front_default;
            ShowSprite(string.IsNullOrEmpty(spriteUrl) ? null : await GetTextureAsync(spriteUrl));

            // height는 10cm 단위라서 10을 곱해 cm로 보여 준다.
            _infoText.text = $"No. {pokemon.id}\n{pokemon.name}\n키 {pokemon.height * 10}cm";
        }
        catch (OperationCanceledException)
        {
            // 기다리는 사이 이 화면이 사라졌으면 아무것도 건드리지 않는다.
            return;
        }
        catch (UnityWebRequestException exception)
        {
            // 없는 번호나 이름이면 PokéAPI가 404로 답한다.
            ShowSprite(null);
            _infoText.text = exception.ResponseCode == 404
                ? $"'{query}' 포켓몬을 찾지 못했습니다."
                : $"검색하지 못했습니다: {exception.Error}";
        }

        // 답이 왔으니 버튼을 다시 누를 수 있게 한다.
        _searchButton.interactable = true;
    }

    private async UniTask<PokemonDTO> GetPokemonAsync(string query)
    {
        // 주소 뒤에 도감 번호나 이름을 붙여 GET 요청을 보내고, 화면이 사라지면 기다림을 끊는다.
        using UnityWebRequest request = UnityWebRequest.Get(PokemonApiUrl + query);
        await request.SendWebRequest().WithCancellation(destroyCancellationToken);

        // 받은 JSON 글자에서 필요한 칸만 객체로 읽는다.
        return JsonUtility.FromJson<PokemonDTO>(request.downloadHandler.text);
    }

    private async UniTask<Texture2D> GetTextureAsync(string url)
    {
        // 그림 주소로 텍스처 요청을 보내고, 화면이 사라지면 기다림을 끊는다.
        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        await request.SendWebRequest().WithCancellation(destroyCancellationToken);

        // 받은 PNG를 텍스처로 꺼낸다.
        return DownloadHandlerTexture.GetContent(request);
    }

    private void ShowSprite(Texture2D texture)
    {
        // 앞에 받은 텍스처는 저절로 지워지지 않으므로 바꾸기 전에 지운다.
        DestroySpriteTexture();

        // 작은 도트 그림이 크게 늘어나도 흐려지지 않게 픽셀 그대로 키운다.
        if (texture != null)
        {
            texture.filterMode = FilterMode.Point;
        }

        // 그림이 없으면 RawImage를 숨겨 흰 네모가 보이지 않게 한다.
        _spriteImage.texture = texture;
        _spriteImage.enabled = texture != null;
    }

    private void DestroySpriteTexture()
    {
        // 지금 띄운 텍스처가 있으면 지운다.
        if (_spriteImage != null && _spriteImage.texture != null)
        {
            Destroy(_spriteImage.texture);
        }
    }

    // PokéAPI /pokemon/{입력값} 응답 가운데 쓰는 칸만 담는다. 필드 이름을 JSON 키와 같게 짓는다.
    [Serializable]
    private class PokemonDTO
    {
        public int id;
        public string name;
        public int height;
        public PokemonSpritesDTO sprites;
    }

    // sprites 칸 안의 정면 그림 주소.
    [Serializable]
    private class PokemonSpritesDTO
    {
        public string front_default;
    }
}
