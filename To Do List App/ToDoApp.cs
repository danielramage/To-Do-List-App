using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using static System.Net.Mime.MediaTypeNames;

namespace To_Do_List_App
{
    public class ToDoApp : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D background1;
        private Texture2D background2;
        ListOfTasks taskList;
        int offset;
        SpriteFont textFont;

        public ToDoApp()
        {
            _graphics = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferHeight = 600,
                PreferredBackBufferWidth = 800
            };
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            taskList = new ListOfTasks();
            offset = 0;

            //For testing only, add 2 tasks
            taskList.AddTask("Complete To Do List App");
            taskList.AddTask("Apply to Jobs");
            taskList.AddTask("Task");
            taskList.AddTask("Task");
            taskList.AddTask("Task");
            taskList.AddTask("Task");

            //TODO: Once saving is added load saved list here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            textFont = Content.Load<SpriteFont>("TaskFont");
            background1 = Content.Load<Texture2D>("taskbackground1");
            background2 = Content.Load<Texture2D>("taskbackground2");

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            //Loop through list of tasks
            int index = 0;
            foreach(ListEntry task in taskList.GetList())
            {
                int position = (index * 50) + offset;

                //Draw background

                if(index % 2 == 0)
                {
                    _spriteBatch.Draw(background1, new Vector2(0, position), Color.White);
                }
                else
                {
                    _spriteBatch.Draw(background2, new Vector2(0, position), Color.White);
                }

                //If Checked off, Draw Check

                //Draw Task
                _spriteBatch.DrawString(textFont, task.GetEntry(), new Vector2(50, position), Color.Black,
        0, new Vector2(0,0), 1.0f, SpriteEffects.None, 0.5f);

                index++;
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
