namespace Qfc.Compartilhado;

public interface IFieldProtector
{
    string Protect(string value);
    string BlindIndex(string value);
}
