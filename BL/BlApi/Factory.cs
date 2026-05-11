namespace BlApi;

public static class Factory
{
    private static IBl? instance;
    public static IBl Get() => instance ??= new BlImplementation.Bl();
}
