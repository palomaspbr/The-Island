using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>
/// The answers of one level. Only their SHA-256 is kept, so they can't be read in the project.
/// Hash the answer in small letters and without spaces around it.
/// </summary>
[CreateAssetMenu(menuName = "The Island/Riddle")]
public class Riddle : ScriptableObject
{
    [Tooltip("SHA-256 of the Portuguese answer.")]
    [SerializeField] private string portugueseAnswerHash;
    [Tooltip("SHA-256 of the English answer.")]
    [SerializeField] private string englishAnswerHash;

    public bool IsCorrect(string answer)
    {
        // Morse and tap code have no capital letters, so the player can't know which ones to use.
        string normalized = answer.Trim().ToLowerInvariant();
        return Hash(normalized) == GameLanguage.Choose(portugueseAnswerHash, englishAnswerHash);
    }

    public static string Hash(string text)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            StringBuilder hash = new StringBuilder();
            foreach (byte part in sha256.ComputeHash(Encoding.UTF8.GetBytes(text)))
            {
                hash.Append(part.ToString("x2"));
            }
            return hash.ToString();
        }
    }
}
