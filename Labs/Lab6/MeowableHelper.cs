class MeowableHelper
{
    public static void GetMeows(IEnumerable<IMeowable> mewers)
    {
        foreach (IMeowable mewer in mewers)
        {
            mewer.Meow();
        };
    }
}