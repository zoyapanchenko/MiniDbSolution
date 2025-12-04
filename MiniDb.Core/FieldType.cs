namespace MiniDb.Core;

public enum FieldType
{
    Integer,
    Real,
    Char,
    String,
    HtmlFile,   // шлях до html-файлу
    StringInvl  // інтервал у строковому форматі, наприклад "A..Z"
}
