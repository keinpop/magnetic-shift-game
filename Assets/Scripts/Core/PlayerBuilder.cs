using UnityEngine;


/// Собирает полноценный префаб игрока в рантайме:
/// Capsule + Rigidbody + все контроллеры + дочерняя камера.
/// Возвращает объект игрока; камеру вытащить через player.GetComponentInChildren&lt;Camera&gt;().

public static class PlayerBuilder
{
    public static GameObject BuildPlayer(Vector3 spawnPosition, Polarity startPolarity = Polarity.Negative)
    {
        // Удалим стандартный MainCamera, если уже есть
        var existingCam = Camera.main;
        if (existingCam != null) Object.Destroy(existingCam.gameObject);

        // Капсула игрока
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.layer = LayerMask.NameToLayer("Default");
        player.transform.position = spawnPosition;

        // Сделаем капсулу невидимой (от первого лица)
        Object.Destroy(player.GetComponent<Renderer>());

        var capCol = player.GetComponent<CapsuleCollider>();
        capCol.height = 1.8f;
        capCol.radius = 0.4f;
        capCol.center = Vector3.zero;

        // Rigidbody
        var rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.linearDamping = 2.5f;
        rb.angularDamping = 10f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Камера
        var camHolder = new GameObject("CameraHolder");
        camHolder.transform.SetParent(player.transform, false);
        camHolder.transform.localPosition = new Vector3(0f, 0.7f, 0f);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(camHolder.transform, false);
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.05f;
        camGo.AddComponent<AudioListener>();

        // Контроллеры
        var polarity = player.AddComponent<PlayerPolarityController>();
        // Установим стартовое значение через reflection-less путь: свой метод SetPolarity после Start
        // (просто задаём поле по умолчанию через инспектор-сериализацию мы не можем, поэтому выставим сразу)
        polarity.SetPolarity(startPolarity);

        var mag = player.AddComponent<MagneticForceCalculator>();
        mag.forceConstant = 40f;
        mag.maxForce = 25f;
        mag.maxRange = 10f;
        mag.minDistance = 1.3f;

        var wallWalk = player.AddComponent<WallWalkController>();

        var fps = player.AddComponent<FirstPersonController>();
        fps.cameraHolder = camHolder.transform;
        fps.moveSpeed = 5f;
        fps.jumpForce = 7f;

        player.AddComponent<MagneticJumpBooster>();

        return player;
    }
}
