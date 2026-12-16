namespace OwlStudio {
// Outfit IDs 1–24 are saved to appearance/favorites. Festival layers never enter those files.
static class WardrobeIds {
    public const int FirstMenswear=21, LastMenswear=24;
    public const int FirstFestival=101, LastFestival=108;
    const int FirstFestivalArt=21;
    public static bool IsMenswear(int id){return id>=FirstMenswear&&id<=LastMenswear;}
    public static bool IsFestival(int id){return id>=FirstFestival&&id<=LastFestival;}
    public static int SpecialArtId(int id){
        if(IsFestival(id))return FirstFestivalArt+id-FirstFestival;
        return id>=17&&id<=20?id:0;
    }
    public static readonly int[][] HolidayLooks={
        new[]{FirstFestival,62,0,0,0,29},new[]{FirstFestival+1,63,0,0,0,70},new[]{FirstFestival+2,64,0,0,0,61},new[]{FirstFestival+3,65,0,0,0,57},
        new[]{FirstFestival+4,66,0,0,24,28},new[]{FirstFestival+5,67,0,0,0,50},new[]{FirstFestival+6,68,0,0,0,55},new[]{FirstFestival+7,69,0,0,0,56}
    };
}
}
