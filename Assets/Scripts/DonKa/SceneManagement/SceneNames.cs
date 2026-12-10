namespace DonKa
{
    public enum SceneId
    {
        MainMenu,
        Game,
        SelectSong,
        SelectSongDifficulty,
        SelectBackgroundCharacter,
    }

    public static class SceneNames
    {
        public const string MainMenu = "MainMenuScene";
        public const string Game = "MainGamePlayScene";
        public const string SelectSong = "SelectSongScene";
        public const string SelectSongDifficulty = "SelectSongDifficultyScene";
        public const string SelectBackgroundCharacter = "SelectBGCScene";

        public static string GetName(SceneId id)
        {
            switch (id)
            {
                case SceneId.MainMenu: return MainMenu;
                case SceneId.Game: return Game;
                case SceneId.SelectSong: return SelectSong;
                case SceneId.SelectSongDifficulty: return SelectSongDifficulty;
                case SceneId.SelectBackgroundCharacter: return SelectBackgroundCharacter;
                default: return string.Empty;
            }
        }
    }
}