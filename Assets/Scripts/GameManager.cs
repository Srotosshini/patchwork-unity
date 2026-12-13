using System.Collections;
using UnityEngine;

// @role runs the game: title, story, levels, win, game over and ending
// @calls WormController LevelRoom LevelCamera GameUI SoundPlayer TitleStage EndingStage Levels
// @tune gameOverDelay:float:0.2-3:time to see what happened before the card appears
// @tune winDelay:float:0.2-3:time to enjoy the new friend before the card appears
// @tune storyLineSeconds:float:1-6:how long each line of the opening story stays
// The game is always in one of these states, and everything else is told what to do from here.
public class GameManager : MonoBehaviour
{
    enum Screen { Title, Story, Playing, Paused, GameOver, Win, Ending }

    [SerializeField] float gameOverDelay = 0.9f;
    [SerializeField] float winDelay = 1.2f;
    [SerializeField] float storyLineSeconds = 3.2f;

    public LevelRoom[] rooms;
    public WormController player;
    public LevelCamera cam;
    public GameUI ui;
    public SoundPlayer sound;
    public TitleStage title;
    public EndingStage ending;

    const string DoneKey = "patchwork-levels-done";
    static readonly string[] Story =
    {
        "In a forgotten craft room, everyone had fallen asleep...",
        "...except one little Worm, sewn from leftover scraps.",
        "It dreamed of the sunshine outside, but the window was too high.",
        "So it set off to wake some friends!",
    };

    Screen screen;
    int level;

    public int LevelsDone
    {
        get => PlayerPrefs.GetInt(DoneKey, 0);
        private set { PlayerPrefs.SetInt(DoneKey, value); PlayerPrefs.Save(); }
    }

    void Start()
    {
        player.Happened += OnHappened;
        ShowTitle();
    }

    public void ShowTitle()
    {
        StopAllCoroutines();
        screen = Screen.Title;
        player.controlEnabled = false;
        HideRooms();
        ending.gameObject.SetActive(false);
        title.Show(LevelsDone);
        cam.ShowPlace(title.Centre, title.viewSize);
        ui.ShowTitle(LevelsDone, rooms.Length, PressPlay, StartLevel);
    }

    public void PressPlay()
    {
        sound.Play("button");
        if (LevelsDone == 0) StartCoroutine(TellStory());
        else StartLevel(LevelsDone < rooms.Length ? LevelsDone : 0);
    }

    IEnumerator TellStory()
    {
        screen = Screen.Story;
        ui.HideAll();
        foreach (string line in Story)
        {
            ui.ShowCaption(line);
            yield return new WaitForSeconds(storyLineSeconds);
        }
        StartLevel(0);
    }

    public void StartLevel(int index)
    {
        StopAllCoroutines();
        level = index;
        screen = Screen.Playing;
        title.gameObject.SetActive(false);
        ending.gameObject.SetActive(false);
        HideRooms();
        rooms[index].gameObject.SetActive(true);
        player.EnterRoom(rooms[index]);
        player.controlEnabled = true;
        cam.ShowRoom(rooms[index]);
        ui.ShowHud(index, rooms[index].Level);
    }

    void HideRooms()
    {
        foreach (LevelRoom room in rooms) room.gameObject.SetActive(false);
    }

    // Called for everything that happens during a move.
    void OnHappened(MoveEvent e)
    {
        switch (e.type)
        {
            case MoveEventType.Blocked: sound.Play("bump"); break;
            case MoveEventType.Pushed: sound.Play("push"); break;
            case MoveEventType.Moved: sound.Play("step"); break;
            case MoveEventType.Collected: sound.Play("pickup"); break;
            case MoveEventType.WormFell:
            case MoveEventType.CrateFell:
                sound.Play("land");
                cam.Shake(0.02f * Mathf.Min(e.distance, 4));
                break;
            case MoveEventType.Died: StartCoroutine(ShowGameOver(e.cause)); break;
            case MoveEventType.Won: StartCoroutine(ShowWin()); break;
        }
    }

    IEnumerator ShowGameOver(string cause)
    {
        screen = Screen.GameOver;
        player.controlEnabled = false;
        sound.Play("lose");
        yield return new WaitForSeconds(gameOverDelay);
        string heading = cause == "thorns" ? "Oops! Tangled up!" : "Oops! Too far to fall!";
        ui.ShowCard(heading, "Go back one move, or start this level again?", "Undo", UndoDeath, "Restart", () => StartLevel(level));
    }

    public void UndoDeath()
    {
        player.Undo();
        Resume();
    }

    IEnumerator ShowWin()
    {
        screen = Screen.Win;
        player.controlEnabled = false;
        sound.Play("win");
        LevelsDone = Mathf.Max(LevelsDone, level + 1);
        yield return new WaitForSeconds(winDelay);
        bool last = level == rooms.Length - 1;
        ui.ShowCard("A new friend!", $"The {rooms[level].Level.itemName} woke up. {player.Moves} moves.",
            last ? "The ending" : "Next level", NextLevel, "Play again", () => StartLevel(level));
    }

    public void NextLevel()
    {
        sound.Play("button");
        if (level < rooms.Length - 1) StartLevel(level + 1);
        else StartCoroutine(ShowEnding());
    }

    IEnumerator ShowEnding()
    {
        screen = Screen.Ending;
        HideRooms();
        ui.HideAll();
        yield return ending.Play(cam, ui, sound);
        ui.ShowCard("The End", "Thank you for playing!\nA game by Maliha Nahiyan Srotosshini", "Title", ShowTitle, "Play again", () => StartLevel(0));
    }

    void Resume()
    {
        screen = Screen.Playing;
        player.controlEnabled = true;
        ui.ShowHud(level, rooms[level].Level);
    }

    void Update()
    {
        if (screen == Screen.Playing) ui.SetObjective(level, rooms[level].Level, player.State.hasItem);
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (screen == Screen.Story) StartLevel(0);
        else if (screen == Screen.Paused) Resume();
        else if (screen == Screen.Playing)
        {
            screen = Screen.Paused;
            player.controlEnabled = false;
            ui.ShowCard("Paused", "Take your time. M turns the music off or on.", "Keep playing", Resume, "Title", ShowTitle);
        }
    }
}
