using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;

class CubeGame : GameWindow
{
    private int vertexBufferObject;
    private int vertexArrayObject;
    private int shaderProgram;
    private int elementBufferObject;

    private float rotacionX = 0.0f;
    private float rotacionY = 0.0f;

    private readonly float[] vertices = {
        // Cara frontal (rojo)
        -0.5f, -0.5f,  0.5f,  1f, 0f, 0f,
         0.5f, -0.5f,  0.5f,  1f, 0f, 0f,
         0.5f,  0.5f,  0.5f,  1f, 0f, 0f,
        -0.5f,  0.5f,  0.5f,  1f, 0f, 0f,

        // Cara derecha (verde)
         0.5f, -0.5f,  0.5f,  0f, 1f, 0f,
         0.5f, -0.5f, -0.5f,  0f, 1f, 0f,
         0.5f,  0.5f, -0.5f,  0f, 1f, 0f,
         0.5f,  0.5f,  0.5f,  0f, 1f, 0f,

        // Cara trasera (azul)
         0.5f, -0.5f, -0.5f,  0f, 0f, 1f,
        -0.5f, -0.5f, -0.5f,  0f, 0f, 1f,
        -0.5f,  0.5f, -0.5f,  0f, 0f, 1f,
         0.5f,  0.5f, -0.5f,  0f, 0f, 1f,

        // Cara izquierda (amarillo)
        -0.5f, -0.5f, -0.5f,  1f, 1f, 0f,
        -0.5f, -0.5f,  0.5f,  1f, 1f, 0f,
        -0.5f,  0.5f,  0.5f,  1f, 1f, 0f,
        -0.5f,  0.5f, -0.5f,  1f, 1f, 0f,

        // Cara superior (cian)
        -0.5f,  0.5f,  0.5f,  0f, 1f, 1f,
         0.5f,  0.5f,  0.5f,  0f, 1f, 1f,
         0.5f,  0.5f, -0.5f,  0f, 1f, 1f,
        -0.5f,  0.5f, -0.5f,  0f, 1f, 1f,

        // Cara inferior (magenta)
        -0.5f, -0.5f, -0.5f,  1f, 0f, 1f,
         0.5f, -0.5f, -0.5f,  1f, 0f, 1f,
         0.5f, -0.5f,  0.5f,  1f, 0f, 1f,
        -0.5f, -0.5f,  0.5f,  1f, 0f, 1f,
    };

    private readonly uint[] indices = {
        // frontal
        0, 1, 2, 2, 3, 0,
        // derecha
        4, 5, 6, 6, 7, 4,
        // trasera
        8, 9,10,10,11, 8,
        // izquierda
       12,13,14,14,15,12,
        // superior
       16,17,18,18,19,16,
        // inferior
       20,21,22,22,23,20
    };

    public CubeGame() : base(GameWindowSettings.Default, NativeWindowSettings.Default)
    {
        Size = new Vector2i(800, 600);
        Title = "Cubo 3D con teclas en OpenTK";
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.1f, 0.1f, 0.1f, 1.0f);
        GL.Enable(EnableCap.DepthTest);

        vertexArrayObject = GL.GenVertexArray();
        GL.BindVertexArray(vertexArrayObject);

        vertexBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

        elementBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, elementBufferObject);
        GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

        string vertexShaderSource = @"
            #version 330 core
            layout (location = 0) in vec3 aPosition;
            layout (location = 1) in vec3 aColor;
            out vec3 fragColor;
            uniform mat4 model;
            uniform mat4 view;
            uniform mat4 projection;
            void main()
            {
                gl_Position = projection * view * model * vec4(aPosition, 1.0);
                fragColor = aColor;
            }";

        string fragmentShaderSource = @"
            #version 330 core
            in vec3 fragColor;
            out vec4 FragColor;
            void main()
            {
                FragColor = vec4(fragColor, 1.0);
            }";

        int vertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(vertexShader, vertexShaderSource);
        GL.CompileShader(vertexShader);

        int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(fragmentShader, fragmentShaderSource);
        GL.CompileShader(fragmentShader);

        shaderProgram = GL.CreateProgram();
        GL.AttachShader(shaderProgram, vertexShader);
        GL.AttachShader(shaderProgram, fragmentShader);
        GL.LinkProgram(shaderProgram);
        GL.UseProgram(shaderProgram);

        GL.DeleteShader(vertexShader);
        GL.DeleteShader(fragmentShader);

        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
        GL.EnableVertexAttribArray(1);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        var input = KeyboardState;
        float velocidad = 2.5f;

        if (input.IsKeyDown(Keys.Left))
            rotacionY -= velocidad * (float)args.Time;

        if (input.IsKeyDown(Keys.Right))
            rotacionY += velocidad * (float)args.Time;

        if (input.IsKeyDown(Keys.Up))
            rotacionX -= velocidad * (float)args.Time;

        if (input.IsKeyDown(Keys.Down))
            rotacionX += velocidad * (float)args.Time;
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        Matrix4 model = Matrix4.CreateRotationY(rotacionY) * Matrix4.CreateRotationX(rotacionX);
        Matrix4 view = Matrix4.LookAt(new Vector3(3, 2, 5), Vector3.Zero, Vector3.UnitY);
        Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45f),
            Size.X / (float)Size.Y, 0.1f, 100f);

        int modelLocation = GL.GetUniformLocation(shaderProgram, "model");
        int viewLocation = GL.GetUniformLocation(shaderProgram, "view");
        int projectionLocation = GL.GetUniformLocation(shaderProgram, "projection");

        GL.UniformMatrix4(modelLocation, false, ref model);
        GL.UniformMatrix4(viewLocation, false, ref view);
        GL.UniformMatrix4(projectionLocation, false, ref projection);

        GL.UseProgram(shaderProgram);
        GL.BindVertexArray(vertexArrayObject);
        GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);

        SwapBuffers();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, Size.X, Size.Y);
    }

    protected override void OnUnload()
    {
        GL.DeleteBuffer(vertexBufferObject);
        GL.DeleteBuffer(elementBufferObject);
        GL.DeleteVertexArray(vertexArrayObject);
        GL.DeleteProgram(shaderProgram);
        base.OnUnload();
    }

    static void Main()
    {
        using (var game = new CubeGame())
        {
            game.Run();
        }
    }
}
