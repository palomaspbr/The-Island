using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Solves every riddle from what is in the scenes, in both languages, and checks it against the saved answer.
/// The answers are not written here, because this repository is public.
/// </summary>
public class RiddleTests
{
    private Language languageBefore;

    [SetUp]
    public void RememberLanguage() => languageBefore = GameLanguage.Current;

    [TearDown]
    public void RestoreLanguage() => GameLanguage.Current = languageBefore;

    [Test]
    public void Level1_MorseSaysTheAnswer([Values] Language language)
    {
        Riddle riddle = Open("3 - Level1", language);
        SerializedObject button = new SerializedObject(Object.FindFirstObjectByType<Button>());
        string field = GameLanguage.Choose("_audioClip", "_audioClipEnglish");
        string path = AssetDatabase.GetAssetPath(button.FindProperty(field).objectReferenceValue);

        AssertAccepted(riddle, MorseReader.Read(path));
    }

    [Test]
    public void Level2_TapsSayTheAnswer([Values] Language language)
    {
        Riddle riddle = Open("4 - Level2", language);
        TapCodeGame game = Object.FindFirstObjectByType<TapCodeGame>();

        // As the player does it: bump one wall until it goes silent, then the other.
        List<int> taps = new List<int>();
        for (int wall = 1; ; wall = 3 - wall)
        {
            int count = 0;
            while (game.Bump(wall)) count++;
            if (count == 0) break;
            taps.Add(count);
        }

        const string alphabet = "abcdefghijlmnopqrstuvwxyz"; // K shares the place of C
        StringBuilder word = new StringBuilder();
        for (int i = 0; i < taps.Count; i += 2) word.Append(alphabet[(taps[i] - 1) * 5 + taps[i + 1] - 1]);
        AssertAccepted(riddle, word.ToString());
    }

    [Test]
    public void Level2_ResetGoesBackToTheFirstTap()
    {
        Open("4 - Level2", Language.English);
        TapCodeGame game = Object.FindFirstObjectByType<TapCodeGame>();

        int firstTaps = 0;
        while (game.Bump(1)) firstTaps++;
        Assert.IsTrue(game.Bump(2), "The second wall comes after the first.");

        game.StartOver();
        Assert.IsFalse(game.Bump(2), "After a reset, the first wall comes first.");
        for (int tap = 0; tap < firstTaps; tap++) Assert.IsTrue(game.Bump(1));
        Assert.IsFalse(game.Bump(1));
    }

    [Test]
    public void Level3_BarrelsInOrderShowTheAnswer([Values] Language language)
    {
        Riddle riddle = Open("5 - Level3", language);
        BarrelManager barrels = Object.FindFirstObjectByType<BarrelManager>();

        foreach (int number in new[] { 1, 2, 3, 5 }) barrels.Click(number);
        Assert.IsFalse(barrels.fim.activeSelf, "The wrong order must not work.");

        for (int number = 1; number <= 5; number++) barrels.Click(number);
        Assert.IsTrue(barrels.fim.activeSelf);

        SerializedObject label = new SerializedObject(barrels.fim.GetComponent<LocalizedLabel>());
        LocalizedText text = (LocalizedText)label.FindProperty("text").objectReferenceValue;
        AssertAccepted(riddle, text.Current);
    }

    [Test]
    public void Level4_CodeFragmentsHoldTheAnswer([Values] Language language)
    {
        Riddle riddle = Open("6 - Level4", language);
        string map = GameLanguage.Choose("qrcode", "qrcode (English)");
        Tilemap tilemap = Object.FindObjectsByType<Tilemap>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Single(candidate => candidate.name == map);

        AssertAccepted(riddle, MicroQrReader.Read(tilemap));
    }

    [Test]
    public void Level5_ThirteenSpinsDecodeTheText()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/7 - Level5.unity");
        RotDog dog = Object.FindFirstObjectByType<RotDog>();
        string before = Letters(dog.texto);
        string after = Letters(dog.texto_novo_2) + Letters(dog.texto_novo);

        Assert.AreEqual(after, Rot13(before));
    }

    [Test]
    public void Answers_IgnoreCapitalsAndSpaces([Values] Language language)
    {
        GameLanguage.Current = language;
        Riddle riddle = ScriptableObject.CreateInstance<Riddle>();
        SerializedObject data = new SerializedObject(riddle);
        data.FindProperty("portugueseAnswerHash").stringValue = Riddle.Hash("gato");
        data.FindProperty("englishAnswerHash").stringValue = Riddle.Hash("cat");
        data.ApplyModifiedPropertiesWithoutUndo();

        string right = GameLanguage.Choose(" GATO ", " CAT ");
        string otherLanguage = GameLanguage.Choose("cat", "gato");
        Assert.IsTrue(riddle.IsCorrect(right));
        Assert.IsFalse(riddle.IsCorrect(otherLanguage));
        Assert.IsFalse(riddle.IsCorrect(""));
    }

    [Test]
    public void EveryLevel_LeadsToASceneOfTheBuild()
    {
        string[] built = EditorBuildSettings.scenes.Select(scene => System.IO.Path.GetFileNameWithoutExtension(scene.path)).ToArray();
        foreach (string level in new[] { "3 - Level1", "4 - Level2", "5 - Level3", "6 - Level4" })
        {
            EditorSceneManager.OpenScene($"Assets/Scenes/{level}.unity");
            Assert.Contains(Object.FindFirstObjectByType<CheckAnswer>().nextScene, built, level);
        }
    }

    private static Riddle Open(string scene, Language language)
    {
        GameLanguage.Current = language;
        EditorSceneManager.OpenScene($"Assets/Scenes/{scene}.unity");
        SerializedObject check = new SerializedObject(Object.FindFirstObjectByType<CheckAnswer>(FindObjectsInactive.Include));
        return (Riddle)check.FindProperty("riddle").objectReferenceValue;
    }

    private static void AssertAccepted(Riddle riddle, string answer)
    {
        Assert.IsTrue(riddle.IsCorrect(answer), "The answer in small letters.");
        Assert.IsTrue(riddle.IsCorrect(answer.ToUpperInvariant()), "The answer in capitals.");
    }

    private static string Letters(GameObject label)
    {
        return new string(label.GetComponent<TMPro.TMP_Text>().text.ToLowerInvariant().Where(char.IsLetter).ToArray());
    }

    private static string Rot13(string text)
    {
        return new string(text.Select(letter => (char)('a' + (letter - 'a' + 13) % 26)).ToArray());
    }
}
