using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using RetroGame;
using RetroGame.Input;
using RetroGame.Scene;
using RetroGame.Text;
using sam_online_highscore_toolkit;
using SecretAgentMan.OtherResources;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SecretAgentMan.Scenes.IntroductionScenes;

public class StartScene : Scene
{
    private const int LogoY = 30;
    private int _introAnimFrame;
    private int _frameVisiblePart;
    private uint _partTick;
    private const string CreditsText = "programming: anders hesselbom    sound, graphics and music: mats j. larsson    copyright 1989 havet software company";
    private const string TodaysBestPlayersHeader = "the best secret agents today are";
    private int _creditsX;
    private readonly TextBlock _textBlock;
    private KeyboardStateChecker Keyboard { get; }
    private readonly string _lastScoreString;
    private readonly string _todaysBestScoreString;
    private StartSceneState _state;
    private int _gunX;
    private readonly List<int> _logoImageList;
    private int _logoImageListIndex;
    private TextBlockStaticVerticalCenter? _typeWriter;

    private Task<GlobalHighscoreList>? _highscoreUpdate;

    public StartScene(RetroGame.RetroGame parent, int lastScore, int todaysBest, Task<GlobalHighscoreList>? highscoreUpdate = null) : base(parent)
    {
        _highscoreUpdate = highscoreUpdate ?? Game1.HighscoreService.GetGlobalHighscores();
        _gunX = 610;

        _logoImageList =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0,
            14, 14, 13, 13, 12, 12, 11, 11, 10, 10, 9, 9, 8, 8, 7, 7, 6, 6, 5, 5, 4, 4, 3, 3, 2, 2, 1, 1, 0,
            14, 0, 13, 0, 12, 0, 11, 0, 10, 0, 9, 0, 8, 0, 7, 0, 6, 0, 5, 0, 4, 0, 3, 0, 2, 0, 1, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 0,
        ];

        _lastScoreString = $"last score: {lastScore}";
        _todaysBestScoreString = $"best today: {todaysBest}";
        _creditsX = 700;
        Keyboard = new KeyboardStateChecker();
        _textBlock = new TextBlock(CharacterSet.Uppercase);
        _state = StartSceneState.Logo;
        AddToAutoUpdate(Keyboard);
        Game1.HighScore.ResetVisuals(Game1.HighScoreViewY);

        if (Songs.LoaderSong != null && MediaPlayer.State != MediaState.Playing)
            MediaPlayer.Play(Songs.LoaderSong!);
    }

    public override void Update(GameTime gameTime, ulong ticks)
    {
        if (_highscoreUpdate?.IsCompleted == true)
        {
            Game1.GlobalHighscores = _highscoreUpdate.Status == TaskStatus.RanToCompletion
                ? _highscoreUpdate.GetAwaiter().GetResult()
                : GlobalHighscoreList.CreateSubtitleMessage("failed to update global highscore list");

            _highscoreUpdate = null;
        }

        if (ticks <= 10)
        {
            Keyboard.ClearState();
            return;
        }

        if (Keyboard.IsKeyPressed(Keys.Escape))
        {
            Exit();
            return;
        }

        if ((Keyboard.IsFirePressed() || Keyboard.IsPadButtonPressed(Buttons.Start) ) && ticks > 11)
        {
#if DEBUG
            const int zeroBasedLevel = 4;
#else
            const int zeroBasedLevel = 0;
#endif
            Game1.CurrentIngameScene = new IngameScene(Parent, zeroBasedLevel);
            Parent.CurrentScene = new SignScene(Parent, $"level {zeroBasedLevel + 1}", Game1.CurrentIngameScene);
            return;
        }

        if (ticks % 2 == 0)
        {
            _creditsX--;

            if (_creditsX < -940)
                _creditsX = 640;
        }


        _frameVisiblePart += 4;
        _partTick++;

        switch (_state)
        {
            case StartSceneState.Logo when _partTick % 750 == 0:
                _state = StartSceneState.HighScore;
                _partTick = 0;
                break;
            case StartSceneState.HighScore when _partTick % 750 == 0:
                _state = StartSceneState.Instructions;
                _partTick = 0;
                CreateInstructions();
                break;
            case StartSceneState.Instructions when _partTick % 3000 == 0:
                _partTick = 0;
                _state = StartSceneState.Credits;
                break;
            case StartSceneState.Credits when _partTick % 750 == 0:
                _partTick = 0;
                _state = StartSceneState.GlobalHighScore;
                break;
            case StartSceneState.GlobalHighScore when _partTick % 800 == 0:
                _partTick = 0;
                _state = StartSceneState.Logo;
                break;
        }

        if (_introAnimFrame > 90 && ticks % 3 == 0)
        {
            _logoImageListIndex++;

            if (_logoImageListIndex >= _logoImageList.Count)
                _logoImageListIndex = 0;
        }

        switch (_state)
        {
            case StartSceneState.Logo:
            case StartSceneState.HighScore:
                _gunX -= 2;

                if (_gunX < 0)
                    _gunX = 0;

                if (ticks % 2 == 0)
                {
                    if (_introAnimFrame < 100)
                        _introAnimFrame++;
                }

                break;
            case StartSceneState.Instructions:
                _typeWriter!.Act(_partTick);
                break;
            case StartSceneState.Credits:
                break;
            case StartSceneState.GlobalHighScore:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        if (_state == StartSceneState.HighScore)
            Game1.HighScore.Act(ticks);

        base.Update(gameTime, ticks);
    }

    private void CreateInstructions()
    {
        _typeWriter = new TextBlockStaticVerticalCenter(640, 110, 9,
            "MAYOR KOCH HAS CHOSEN YOU AGENT, TO",
            "FIGHT THE RISING CRIME WAVE IN NEW YORK CITY.",
            "",
            "CRIMINALS ARE HIDING AMONG LAW-ABIDING CITIZENS.",
            "YOUR JOB: ELIMINATE EVERY ARMED CRIMINAL.",
            "DO NOT HARM CIVILIANS.",
            "",
            "CLEAR ALL ENEMIES TO REACH THE NEXT STAGE.",
            "",
            "BONUS ITEMS ARE SCATTERED AROUND THE CITY.",
            "NEW ORDERS MAY APPEAR AT ANY TIME. STAY SHARP",
            "AND WATCH THE MAYOR'S MESSAGES.",
            "",
            "GOOD LUCK, AGENT.",
            "THE CITY IS COUNTING ON YOU.");
    }

    public override void Draw(GameTime gameTime, ulong ticks, SpriteBatch spriteBatch)
    {
        switch (_state)
        {
            case StartSceneState.Logo:
                StartSceneResources.StartScreenGun!.Draw(spriteBatch, 0, _gunX, 0);
                break;
            case StartSceneState.HighScore:
                var x = TodaysBestPlayersHeader.Length * 8;
                x = 320 - x / 2;
                _textBlock.DirectDraw(spriteBatch, x, 134, TodaysBestPlayersHeader, ColorPalette.Yellow);
                Game1.HighScore.Draw(spriteBatch, ticks);
                break;
            case StartSceneState.Instructions:
                _typeWriter!.Draw(spriteBatch, ticks);
                break;
            case StartSceneState.Credits:
                StartSceneResources.CreditTexture!.Draw(spriteBatch, 0, 156, 110);
                break;
            case StartSceneState.GlobalHighScore:
                const string header = "all time best players";
                var allTimeHeaderX = 319 - ((header.Length * 8) / 2);
                var itemX = 319 - (("01 - 2020-01-01 - aaa - 9999999".Length * 8) / 2);
                var y = 100;
                _textBlock.DirectDraw(spriteBatch, allTimeHeaderX, y, header, ColorPalette.Yellow);
                y += 16;

                for (var i = 0; i < 25; i++)
                {
                    if (i >= Game1.GlobalHighscores.Count)
                        break;

                    var record = Game1.GlobalHighscores[i];
                    var recordString = $"{i + 1:00} - {record.Date} - {record.PlayerName} - {record.Score:0000000}";
                    _textBlock.DirectDraw(spriteBatch, itemX, y, recordString, ColorPalette.LightGrey);
                    y += 8;
                }
                
                break;
            default:
                throw new ArgumentOutOfRangeException($"StartScene.Draw: {_state}");
        }

        if (_introAnimFrame <= 84)
            StartSceneResources.IntroAnimation!.Draw(spriteBatch, _introAnimFrame, 89, 13);
        else
            StartSceneResources.StartScreenLogo!.Draw(spriteBatch, _logoImageList[_logoImageListIndex], 99, LogoY);

        if (_frameVisiblePart < 360)
            StartSceneResources.StartScreenFrame!.DrawPart(spriteBatch, 0, 0, 640, _frameVisiblePart, 0, 0);
        else
            StartSceneResources.StartScreenFrame!.Draw(spriteBatch, 0, 0, 0);

        _textBlock.DirectDraw(spriteBatch, 11, 342, _todaysBestScoreString, ColorPalette.LightGrey);
        _textBlock.DirectDraw(spriteBatch, 11, 334, _lastScoreString, ColorPalette.LightGrey);
        _textBlock.DirectDraw(spriteBatch, _creditsX, 352, CreditsText, ColorPalette.Green);
        base.Draw(gameTime, ticks, spriteBatch);
    }
}
