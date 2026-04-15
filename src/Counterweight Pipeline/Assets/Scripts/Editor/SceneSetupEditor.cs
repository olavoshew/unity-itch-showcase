using UnityEngine;
using UnityEditor;
using CounterweightPipeline.Building;
using CounterweightPipeline.Slime;
using CounterweightPipeline.Physics;

namespace CounterweightPipeline.Editor
{
    /// <summary>
    /// Editor menu that builds the entire demo scene and all prefabs from code.
    /// Run via menu: Counterweight Pipeline > Setup Scene + Prefabs
    /// </summary>
    public static class SceneSetupEditor
    {
        // Asset Store model paths (Modular Pipeline Pack - Update 1.03, Medium, White)
        private const string PipeStraightModel = "Assets/3D Models/Props/Industrial/Pipeline/Update_1.03/Prefabs/Medium/M_Pipe_L200_White_02.prefab";
        private const string PipeCorner90Model = "Assets/3D Models/Props/Industrial/Pipeline/Update_1.03/Prefabs/Medium/M_Pipe_Corner90_White_13.prefab";
        private const string ValveModel = "Assets/3D Models/Props/Industrial/Pipeline/Update_1.03/Prefabs/Medium/M_Valve01_White_BoltX17_01.prefab";
        private const string ValveHandleModel = "Assets/3D Models/Props/Industrial/Pipeline/Update_1.03/Prefabs/Medium/M_Valve_Handle_White_01.prefab";
        private const string GasTankModel = "Assets/FreeIndustrialModels/GasTank/Prefabs/GasTank.prefab";

        // Gridbox URP materials
        private const string GridboxGrey1 = "Assets/Thirdparty/Ciathyza/Gridbox Prototype Materials/Materials/URP/Prototype_512x512_Grey1.mat";
        private const string GridboxGrey3 = "Assets/Thirdparty/Ciathyza/Gridbox Prototype Materials/Materials/URP/Prototype_512x512_Grey3.mat";
        private const string GridboxOrange = "Assets/Thirdparty/Ciathyza/Gridbox Prototype Materials/Materials/URP/Prototype_512x512_Orange.mat";

        // Industrial props for environment dressing
        private const string PalletModel = "Assets/FreeIndustrialModels/Pallets/Prefabs/Pallet.prefab";
        private const string CableDrumModel = "Assets/FreeIndustrialModels/WoodenCableDrum/Prefabs/WoodenCableDrum.prefab";
        private const string ConcreteTubesModel = "Assets/FreeIndustrialModels/ConcreteTubes/Prefabs/ConcreteTubes.prefab";

        [MenuItem("Counterweight Pipeline/1. Create Materials")]
        public static void CreateMaterials()
        {
            CreateFolder("Assets/Materials");

            CreateLitMaterial("Assets/Materials/M_Ground.mat",
                new Color(0.85f, 0.82f, 0.75f), 0.3f, 0f);

            CreateLitMaterial("Assets/Materials/M_Pipe.mat",
                new Color(0.6f, 0.65f, 0.7f), 0.4f, 0f);

            CreateLitMaterial("Assets/Materials/M_Slime.mat",
                new Color(0.2f, 1f, 0.3f), 0.8f, 2f);

            CreateLitMaterial("Assets/Materials/M_Goal.mat",
                new Color(1f, 0.8f, 0.2f), 0.6f, 0.5f);

            CreateLitMaterial("Assets/Materials/M_Support.mat",
                new Color(0.35f, 0.35f, 0.38f), 0.5f, 0f);

            CreateLitMaterial("Assets/Materials/M_GhostValid.mat",
                new Color(0.2f, 1f, 0.3f, 0.4f), 0.8f, 0f, true);

            CreateLitMaterial("Assets/Materials/M_GhostInvalid.mat",
                new Color(1f, 0.2f, 0.2f, 0.4f), 0.8f, 0f, true);

            CreateLitMaterial("Assets/Materials/M_Anchor.mat",
                new Color(0.9f, 0.6f, 0.1f), 0.3f, 0.3f);

            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Materials created in Assets/Materials/");
        }

        [MenuItem("Counterweight Pipeline/2. Create Prefabs")]
        public static void CreatePrefabs()
        {
            CreateFolder("Assets/Prefabs");
            CreateFolder("Assets/Prefabs/Pieces");

            Material pipeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Pipe.mat");
            Material supportMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Support.mat");
            Material goalMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Goal.mat");
            Material slimeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Slime.mat");

            CreateBlobPrefab(slimeMat);
            CreateStraightPipePrefab(pipeMat, slimeMat);
            CreateElbowPipePrefab(pipeMat, slimeMat);
            CreateSupportStrutPrefab(supportMat);
            CreateSourceValvePrefab(pipeMat, slimeMat);
            CreateGoalTankPrefab(goalMat, slimeMat);

            AssetDatabase.SaveAssets();
            Debug.Log("[Setup] Prefabs created in Assets/Prefabs/Pieces/");
        }

        [MenuItem("Counterweight Pipeline/3. Setup Demo Scene")]
        public static void SetupDemoScene()
        {
            Material groundMat = AssetDatabase.LoadAssetAtPath<Material>(GridboxGrey1);
            if (groundMat == null)
                groundMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Ground.mat");

            Material anchorMat = AssetDatabase.LoadAssetAtPath<Material>(GridboxOrange);
            if (anchorMat == null)
                anchorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Anchor.mat");
            Material ghostValid = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_GhostValid.mat");
            Material ghostInvalid = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_GhostInvalid.mat");

            // Root containers
            var systemsRoot = new GameObject("--- SYSTEMS ---");
            var environmentRoot = new GameObject("--- ENVIRONMENT ---");
            var piecesRoot = new GameObject("--- PLACED PIECES ---");

            // Ground plane
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(30f, 1f, 20f);
            ground.transform.parent = environmentRoot.transform;
            ground.layer = LayerMask.NameToLayer("Default");
            if (groundMat) ground.GetComponent<Renderer>().material = groundMat;
            ground.isStatic = true;

            // Platform for player
            var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.name = "PlayerPlatform";
            platform.transform.position = new Vector3(0f, 0.1f, -5f);
            platform.transform.localScale = new Vector3(4f, 0.2f, 4f);
            platform.transform.parent = environmentRoot.transform;
            if (groundMat) platform.GetComponent<Renderer>().material = groundMat;
            platform.isStatic = true;

            // Anchor pillars (left, center-left, center-right, right)
            CreateAnchorPillar("AnchorLeft", new Vector3(-5f, 0f, 0f), 2f, anchorMat, environmentRoot.transform);
            CreateAnchorPillar("AnchorCenterLeft", new Vector3(-1.5f, 0f, 0f), 1.5f, anchorMat, environmentRoot.transform);
            CreateAnchorPillar("AnchorCenterRight", new Vector3(1.5f, 0f, 0f), 1.2f, anchorMat, environmentRoot.transform);
            CreateAnchorPillar("AnchorRight", new Vector3(5f, 0f, 0f), 2f, anchorMat, environmentRoot.transform);

            // Source valve (left side)
            var sourceValvePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/SourceValve.prefab");
            if (sourceValvePrefab)
            {
                var sourceValve = (GameObject)PrefabUtility.InstantiatePrefab(sourceValvePrefab);
                sourceValve.name = "SourceValve";
                sourceValve.transform.position = new Vector3(-6f, 2.1f, 0f);
                var valveRb = sourceValve.GetComponent<Rigidbody>();
                if (valveRb) valveRb.isKinematic = true;
            }

            // Goal tank (right side)
            var goalTankPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/GoalTank.prefab");
            if (goalTankPrefab)
            {
                var goalTankObj = (GameObject)PrefabUtility.InstantiatePrefab(goalTankPrefab);
                goalTankObj.name = "GoalTank";
                goalTankObj.transform.position = new Vector3(6f, 2.1f, 0f);
                var goalRb = goalTankObj.GetComponent<Rigidbody>();
                if (goalRb) goalRb.isKinematic = true;
            }

            // Player
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1.5f, -5f);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            player.AddComponent<Player.PlayerController>();
            player.AddComponent<Player.BuildInput>();

            var camObj = new GameObject("MainCamera");
            camObj.transform.parent = player.transform;
            camObj.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.1f;
            camObj.AddComponent<AudioListener>();

            // Delete the default camera if it exists
            var defaultCam = GameObject.Find("Main Camera");
            if (defaultCam && defaultCam != camObj)
                Object.DestroyImmediate(defaultCam);

            // Systems
            var gameManager = new GameObject("GameManager");
            gameManager.transform.parent = systemsRoot.transform;
            gameManager.AddComponent<Core.GameManager>();

            var pipeNetwork = new GameObject("PipeNetwork");
            pipeNetwork.transform.parent = systemsRoot.transform;
            var pipeNetComp = pipeNetwork.AddComponent<PipeNetwork>();

            var slimeFlowMgr = new GameObject("SlimeFlowManager");
            slimeFlowMgr.transform.parent = systemsRoot.transform;
            var flowComp = slimeFlowMgr.AddComponent<SlimeFlowManager>();

            // LiquidBlobPool
            var blobPoolObj = new GameObject("LiquidBlobPool");
            blobPoolObj.transform.parent = systemsRoot.transform;
            var blobPool = blobPoolObj.AddComponent<LiquidBlobPool>();
            var blobPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/LiquidBlob.prefab");
            if (blobPrefab != null)
            {
                var poolSO = new SerializedObject(blobPool);
                poolSO.FindProperty("blobPrefab").objectReferenceValue = blobPrefab;
                poolSO.ApplyModifiedProperties();
            }

            var buildSystem = new GameObject("BuildSystem");
            buildSystem.transform.parent = systemsRoot.transform;
            var buildComp = buildSystem.AddComponent<BuildSystem>();

            // Wire up BuildSystem references via SerializedObject
            var buildSO = new SerializedObject(buildComp);
            buildSO.FindProperty("pipeNetwork").objectReferenceValue = pipeNetComp;
            buildSO.FindProperty("piecesParent").objectReferenceValue = piecesRoot.transform;

            // Load prefabs for the piece array
            var straightPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/StraightPipeBeam.prefab");
            var elbowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/ElbowPipeBeam.prefab");
            var supportPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Pieces/SupportStrut.prefab");

            var prefabsProp = buildSO.FindProperty("piecePrefabs");
            prefabsProp.arraySize = 3;
            prefabsProp.GetArrayElementAtIndex(0).objectReferenceValue = straightPrefab;
            prefabsProp.GetArrayElementAtIndex(1).objectReferenceValue = elbowPrefab;
            prefabsProp.GetArrayElementAtIndex(2).objectReferenceValue = supportPrefab;

            buildSO.FindProperty("ghostValidMaterial").objectReferenceValue = ghostValid;
            buildSO.FindProperty("ghostInvalidMaterial").objectReferenceValue = ghostInvalid;
            buildSO.ApplyModifiedProperties();

            // Wire up SlimeFlowManager
            var flowSO = new SerializedObject(flowComp);
            flowSO.FindProperty("pipeNetwork").objectReferenceValue = pipeNetComp;

            // Find valve and goal in scene
            var sourceValveComp = Object.FindFirstObjectByType<ValveInteractable>();
            var goalTankComp = Object.FindFirstObjectByType<GoalTank>();
            if (sourceValveComp)
                flowSO.FindProperty("sourceValve").objectReferenceValue = sourceValveComp;
            if (goalTankComp)
                flowSO.FindProperty("goalTank").objectReferenceValue = goalTankComp;
            flowSO.ApplyModifiedProperties();

            // Wire pre-placed pieces as serialized references (runtime lists are lost on play)
            var netSO = new SerializedObject(pipeNetComp);
            var initialPiecesProp = netSO.FindProperty("initialPieces");
            var scenePieces = new System.Collections.Generic.List<PieceDefinition>();
            if (sourceValveComp)
            {
                var p = sourceValveComp.GetComponent<PieceDefinition>();
                if (p) scenePieces.Add(p);
            }
            if (goalTankComp)
            {
                var p = goalTankComp.GetComponent<PieceDefinition>();
                if (p) scenePieces.Add(p);
            }
            initialPiecesProp.arraySize = scenePieces.Count;
            for (int i = 0; i < scenePieces.Count; i++)
                initialPiecesProp.GetArrayElementAtIndex(i).objectReferenceValue = scenePieces[i];
            netSO.ApplyModifiedProperties();

            // UI
            var hudObj = new GameObject("HUD");
            hudObj.transform.parent = systemsRoot.transform;
            hudObj.AddComponent<UI.HUD>();

            var feedbackObj = new GameObject("SuccessFeedback");
            feedbackObj.transform.parent = systemsRoot.transform;
            feedbackObj.AddComponent<UI.SuccessFeedback>();

            // Lighting
            var existingLight = Object.FindFirstObjectByType<Light>();
            if (existingLight)
            {
                existingLight.color = new Color(1f, 0.96f, 0.9f);
                existingLight.intensity = 1.2f;
                existingLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                existingLight.shadows = LightShadows.Soft;
            }

            // Tutorial cards
            var tutorialRoot = new GameObject("--- TUTORIALS ---");
            CreateTutorialCard(tutorialRoot.transform,
                new Vector3(0f, 2f, -3f), "WELCOME",
                "Walk with WASD. Look around with the mouse.");
            CreateTutorialCard(tutorialRoot.transform,
                new Vector3(-3f, 2.5f, -1f), "BUILD PIPES",
                "Press 1/2/3 to select a pipe type.\nLeft-click to place. Right-click to undo.\nScroll or Q/E to rotate.");
            CreateTutorialCard(tutorialRoot.transform,
                new Vector3(-5.5f, 3f, -1f), "OPEN THE VALVE",
                "Walk up to the green valve and press E\nto start the slime flow.");
            CreateTutorialCard(tutorialRoot.transform,
                new Vector3(0f, 2.5f, 1f), "CONNECT THE PATH",
                "Pipes snap at sockets (yellow dots).\nBuild from valve to the gold tank.");
            CreateTutorialCard(tutorialRoot.transform,
                new Vector3(5.5f, 3f, -1f), "FILL THE TANK",
                "Slime flows through connected pipes.\nFill the gold tank to win!");

            // Environment dressing (industrial props with URP-safe material)
            Material propsMat = AssetDatabase.LoadAssetAtPath<Material>(GridboxGrey3);
            if (propsMat == null)
                propsMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Support.mat");
            var propsRoot = new GameObject("--- PROPS ---");
            InstantiateSceneProp(PalletModel, propsRoot.transform,
                new Vector3(-8f, 0f, -3f), Quaternion.Euler(0f, 15f, 0f), propsMat);
            InstantiateSceneProp(PalletModel, propsRoot.transform,
                new Vector3(-8f, 0f, 3f), Quaternion.Euler(0f, -25f, 0f), propsMat);
            InstantiateSceneProp(CableDrumModel, propsRoot.transform,
                new Vector3(8f, 0f, -4f), Quaternion.identity, propsMat);
            InstantiateSceneProp(ConcreteTubesModel, propsRoot.transform,
                new Vector3(10f, 0f, 3f), Quaternion.Euler(0f, 45f, 0f), propsMat);

            Debug.Log("[Setup] Demo scene built! Save the scene via File > Save Scene.");
        }

        // --- Prefab creation helpers ---

        private static void CreateBlobPrefab(Material slimeMat)
        {
            var root = new GameObject("LiquidBlob");

            // Visual: small sphere
            var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "Mesh";
            visual.transform.parent = root.transform;
            visual.transform.localScale = new Vector3(0.12f, 0.12f, 0.12f);
            if (slimeMat) visual.GetComponent<Renderer>().sharedMaterial = slimeMat;
            // Replace mesh collider with sphere collider on root
            Object.DestroyImmediate(visual.GetComponent<Collider>());

            // SphereCollider
            var col = root.AddComponent<SphereCollider>();
            col.radius = 0.06f;

            // Rigidbody
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 0.05f;
            rb.linearDamping = 1f;
            rb.angularDamping = 0.5f;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            // LiquidBlob component
            root.AddComponent<LiquidBlob>();

            SavePrefab(root, "Assets/Prefabs/Pieces/LiquidBlob.prefab");
        }

        private static void CreateStraightPipePrefab(Material mat, Material slimeMat)
        {
            var root = new GameObject("StraightPipeBeam");

            // Visual: asset store pipe model (or fallback to primitive)
            var visual = InstantiateModel(PipeStraightModel, root.transform, "Mesh",
                Vector3.zero, Quaternion.identity, Vector3.one, mat);
            if (visual == null)
            {
                visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "Mesh";
                visual.transform.parent = root.transform;
                visual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                visual.transform.localScale = new Vector3(0.35f, 1f, 0.35f);
                if (mat) visual.GetComponent<Renderer>().sharedMaterial = mat;
            }

            // Interior trigger for blob tracking
            var interior = new GameObject("Interior");
            interior.transform.parent = root.transform;
            interior.transform.localPosition = Vector3.zero;
            var interiorCol = interior.AddComponent<BoxCollider>();
            interiorCol.isTrigger = true;
            interiorCol.size = new Vector3(0.3f, 0.3f, 2f);

            // Rigidbody
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.linearDamping = 3f;
            rb.angularDamping = 3f;
            rb.isKinematic = true; // Becomes dynamic when placed
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            // Box collider on root for placement raycasts
            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(0.4f, 0.4f, 2f);

            // Remove colliders from visual to avoid double-collider
            foreach (var c in visual.GetComponentsInChildren<Collider>())
                Object.DestroyImmediate(c);

            // Sockets at each end
            var socketA = CreateSocket("SocketA", root.transform, new Vector3(0f, 0f, -1f), Vector3.back);
            var socketB = CreateSocket("SocketB", root.transform, new Vector3(0f, 0f, 1f), Vector3.forward);

            // PieceDefinition
            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.StraightPipe, true, 1f, 5f);

            // PipeBlobTracker (exit guides blobs toward SocketB)
            var tracker = root.AddComponent<PipeBlobTracker>();
            var trackerSO = new SerializedObject(tracker);
            trackerSO.FindProperty("exitSocket").objectReferenceValue = socketB.transform;
            trackerSO.FindProperty("maxBlobCapacity").intValue = 10;
            trackerSO.ApplyModifiedProperties();

            // WeightFromFill
            root.AddComponent<WeightFromFill>();

            // StructuralJointManager
            root.AddComponent<StructuralJointManager>();

            SavePrefab(root, "Assets/Prefabs/Pieces/StraightPipeBeam.prefab");
        }

        private static void CreateElbowPipePrefab(Material mat, Material slimeMat)
        {
            var root = new GameObject("ElbowPipeBeam");

            // Visual: asset store 90-degree corner (or fallback to primitives)
            // Model arms extend along Y and Z; we need arms along -Z and +X.
            // Rotate -90 on X to bring Y-arm to +X, scale 1.5x so arms reach near sockets.
            GameObject cornerVisual = InstantiateModel(PipeCorner90Model, root.transform, "Mesh",
                new Vector3(0.25f, 0f, -0.25f), Quaternion.Euler(-90f, 0f, 0f),
                new Vector3(1.5f, 1.5f, 1.5f), mat);

            if (cornerVisual == null)
            {
                // Fallback: two cylinders forming an L
                var segA = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                segA.name = "MeshA";
                segA.transform.parent = root.transform;
                segA.transform.localPosition = new Vector3(0f, 0f, -0.5f);
                segA.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                segA.transform.localScale = new Vector3(0.35f, 0.5f, 0.35f);
                if (mat) segA.GetComponent<Renderer>().sharedMaterial = mat;
                Object.DestroyImmediate(segA.GetComponent<Collider>());

                var segB = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                segB.name = "MeshB";
                segB.transform.parent = root.transform;
                segB.transform.localPosition = new Vector3(0.5f, 0f, 0f);
                segB.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                segB.transform.localScale = new Vector3(0.35f, 0.5f, 0.35f);
                if (mat) segB.GetComponent<Renderer>().sharedMaterial = mat;
                Object.DestroyImmediate(segB.GetComponent<Collider>());

                var corner = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                corner.name = "Corner";
                corner.transform.parent = root.transform;
                corner.transform.localPosition = Vector3.zero;
                corner.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
                if (mat) corner.GetComponent<Renderer>().sharedMaterial = mat;
                Object.DestroyImmediate(corner.GetComponent<Collider>());
            }

            // Interior triggers for blob tracking (two arms of the L)
            var interiorA = new GameObject("InteriorA");
            interiorA.transform.parent = root.transform;
            interiorA.transform.localPosition = new Vector3(0f, 0f, -0.5f);
            var interiorACol = interiorA.AddComponent<BoxCollider>();
            interiorACol.isTrigger = true;
            interiorACol.size = new Vector3(0.3f, 0.3f, 1f);

            var interiorB = new GameObject("InteriorB");
            interiorB.transform.parent = root.transform;
            interiorB.transform.localPosition = new Vector3(0.5f, 0f, 0f);
            var interiorBCol = interiorB.AddComponent<BoxCollider>();
            interiorBCol.isTrigger = true;
            interiorBCol.size = new Vector3(1f, 0.3f, 0.3f);

            // Rigidbody
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1.2f;
            rb.linearDamping = 3f;
            rb.angularDamping = 3f;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            // Compound collider
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0.25f, 0f, -0.25f);
            col.size = new Vector3(1.4f, 0.4f, 1.4f);

            // Sockets
            CreateSocket("SocketA", root.transform, new Vector3(0f, 0f, -1f), Vector3.back);
            CreateSocket("SocketB", root.transform, new Vector3(1f, 0f, 0f), Vector3.right);

            // Components
            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.ElbowPipe, true, 1.2f, 5.5f);

            // PipeBlobTracker (exit guides blobs toward SocketB)
            var socketBObj = root.transform.Find("SocketB");
            var tracker = root.AddComponent<PipeBlobTracker>();
            var trackerSO = new SerializedObject(tracker);
            trackerSO.FindProperty("exitSocket").objectReferenceValue = socketBObj;
            trackerSO.FindProperty("maxBlobCapacity").intValue = 8;
            trackerSO.FindProperty("guideForce").floatValue = 1.5f;
            trackerSO.ApplyModifiedProperties();

            root.AddComponent<WeightFromFill>();
            root.AddComponent<StructuralJointManager>();

            SavePrefab(root, "Assets/Prefabs/Pieces/ElbowPipeBeam.prefab");
        }

        private static void CreateSupportStrutPrefab(Material mat)
        {
            var root = new GameObject("SupportStrut");

            // Gridbox material for a cleaner prototype look
            Material gridMat = AssetDatabase.LoadAssetAtPath<Material>(GridboxGrey3);

            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visual.name = "Mesh";
            visual.transform.parent = root.transform;
            visual.transform.localScale = new Vector3(0.25f, 0.25f, 1.8f);
            visual.GetComponent<Renderer>().sharedMaterial = gridMat ? gridMat : mat;
            Object.DestroyImmediate(visual.GetComponent<Collider>());

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 0.5f;
            rb.linearDamping = 5f;
            rb.angularDamping = 5f;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(0.25f, 0.25f, 1.8f);

            // Sockets (structural only, no slime flow)
            CreateSocket("SocketA", root.transform, new Vector3(0f, 0f, -0.9f), Vector3.back);
            CreateSocket("SocketB", root.transform, new Vector3(0f, 0f, 0.9f), Vector3.forward);

            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.SupportStrut, false, 0.5f, 0.5f);

            root.AddComponent<StructuralJointManager>();

            SavePrefab(root, "Assets/Prefabs/Pieces/SupportStrut.prefab");
        }

        private static void CreateSourceValvePrefab(Material mat, Material slimeMat)
        {
            var root = new GameObject("SourceValve");

            // Visual: asset store valve model (or fallback to primitives)
            var valveBody = InstantiateModel(ValveModel, root.transform, "Base",
                Vector3.zero, Quaternion.identity, Vector3.one * 1.15f, mat);

            if (valveBody == null)
            {
                var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                baseObj.name = "Base";
                baseObj.transform.parent = root.transform;
                baseObj.transform.localScale = new Vector3(0.5f, 0.3f, 0.5f);
                if (mat) baseObj.GetComponent<Renderer>().sharedMaterial = mat;
                Object.DestroyImmediate(baseObj.GetComponent<Collider>());
            }

            // Valve handle model (or fallback sphere)
            var handle = InstantiateModel(ValveHandleModel, root.transform, "Handle",
                new Vector3(0f, 0.35f, 0f), Quaternion.identity, Vector3.one * 1.3f, mat);
            if (handle == null)
            {
                handle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                handle.name = "Handle";
                handle.transform.parent = root.transform;
                handle.transform.localPosition = new Vector3(0f, 0.4f, 0f);
                handle.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                Object.DestroyImmediate(handle.GetComponent<Collider>());
            }

            // Spawn point for blobs (at the output socket)
            var spawnPoint = new GameObject("BlobSpawnPoint");
            spawnPoint.transform.parent = root.transform;
            spawnPoint.transform.localPosition = new Vector3(0f, 0f, 0.4f);
            spawnPoint.transform.localRotation = Quaternion.LookRotation(Vector3.forward, Vector3.up);

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 10f;
            rb.isKinematic = true;

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(0.6f, 1f, 0.6f);

            // Output socket (flow comes out to the right)
            CreateSocket("SocketOut", root.transform, new Vector3(0f, 0f, 0.4f), Vector3.forward,
                SocketDirection.Out);

            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.StraightPipe, true, 10f, 10f);

            // BlobEmitter (replaces SlimeSegment)
            var emitter = root.AddComponent<BlobEmitter>();
            var emitterSO = new SerializedObject(emitter);
            emitterSO.FindProperty("spawnPoint").objectReferenceValue = spawnPoint.transform;
            emitterSO.ApplyModifiedProperties();

            var valve = root.AddComponent<ValveInteractable>();
            var valveSO = new SerializedObject(valve);
            valveSO.FindProperty("handleTransform").objectReferenceValue = handle.transform;
            valveSO.FindProperty("sourcePiece").objectReferenceValue = piece;
            valveSO.ApplyModifiedProperties();

            SavePrefab(root, "Assets/Prefabs/Pieces/SourceValve.prefab");
        }

        private static void CreateGoalTankPrefab(Material goalMat, Material slimeMat)
        {
            var root = new GameObject("GoalTank");

            // Visual: asset store gas tank model (or fallback to cube)
            // GasTank is ~7.58x4.47x3.34, scaled down to fit ~1.2 box
            var tank = InstantiateModel(GasTankModel, root.transform, "TankBody",
                Vector3.zero, Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.3f, goalMat);
            if (tank == null)
            {
                tank = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tank.name = "TankBody";
                tank.transform.parent = root.transform;
                tank.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                if (goalMat) tank.GetComponent<Renderer>().sharedMaterial = goalMat;
                Object.DestroyImmediate(tank.GetComponent<Collider>());
            }

            // Fill mesh (scales up as tank fills)
            var fill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fill.name = "FillMesh";
            fill.transform.parent = root.transform;
            fill.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            fill.transform.localScale = new Vector3(1f, 0.01f, 1f);
            if (slimeMat) fill.GetComponent<Renderer>().sharedMaterial = slimeMat;
            Object.DestroyImmediate(fill.GetComponent<Collider>());

            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 10f;
            rb.isKinematic = true;

            var col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(1.2f, 1.2f, 1.2f);

            // Trigger collider for catching blobs
            var catchZone = new GameObject("CatchZone");
            catchZone.transform.parent = root.transform;
            catchZone.transform.localPosition = Vector3.zero;
            var catchCol = catchZone.AddComponent<BoxCollider>();
            catchCol.isTrigger = true;
            catchCol.size = new Vector3(1.0f, 1.0f, 1.0f);

            // Input socket (flow comes in from the left)
            CreateSocket("SocketIn", root.transform, new Vector3(0f, 0f, -0.7f), Vector3.back,
                SocketDirection.In);

            var piece = root.AddComponent<PieceDefinition>();
            SetPieceFields(piece, Core.PieceType.StraightPipe, true, 10f, 10f);

            var goalTank = root.AddComponent<GoalTank>();
            var goalSO = new SerializedObject(goalTank);
            goalSO.FindProperty("fillMesh").objectReferenceValue = fill.transform;
            goalSO.FindProperty("fillRenderer").objectReferenceValue = fill.GetComponent<Renderer>();
            goalSO.FindProperty("maxFillScaleY").floatValue = 1f;
            goalSO.ApplyModifiedProperties();

            SavePrefab(root, "Assets/Prefabs/Pieces/GoalTank.prefab");
        }

        // --- Utility ---

        /// <summary>
        /// Instantiate an asset store prefab as a visual child, stripping all colliders.
        /// Returns null if the asset is not found (caller should provide fallback).
        /// </summary>
        private static GameObject InstantiateModel(string assetPath, Transform parent,
            string name, Vector3 localPos, Quaternion localRot, Vector3 localScale,
            Material overrideMat = null)
        {
            var modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (modelPrefab == null)
            {
                Debug.LogWarning($"[Setup] Model not found: {assetPath}, using fallback primitive");
                return null;
            }

            var instance = Object.Instantiate(modelPrefab);
            instance.name = name;
            instance.transform.parent = parent;
            instance.transform.localPosition = localPos;
            instance.transform.localRotation = localRot;
            instance.transform.localScale = localScale;

            // Strip all colliders (gameplay colliders are on root)
            foreach (var col in instance.GetComponentsInChildren<Collider>())
                Object.DestroyImmediate(col);

            // Override material to avoid pink Standard-shader assets in URP
            if (overrideMat != null)
            {
                foreach (var r in instance.GetComponentsInChildren<Renderer>())
                {
                    var mats = r.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++)
                        mats[i] = overrideMat;
                    r.sharedMaterials = mats;
                }
            }

            return instance;
        }

        private static void InstantiateSceneProp(string assetPath, Transform parent,
            Vector3 worldPos, Quaternion rotation, Material overrideMat = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null) return;

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.parent = parent;
            instance.transform.position = worldPos;
            instance.transform.rotation = rotation;
            instance.isStatic = true;

            if (overrideMat != null)
            {
                foreach (var r in instance.GetComponentsInChildren<Renderer>())
                {
                    var mats = r.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++)
                        mats[i] = overrideMat;
                    r.sharedMaterials = mats;
                }
            }
        }

        private static void CreateTutorialCard(Transform parent, Vector3 position,
            string title, string description)
        {
            var card = new GameObject($"Tutorial_{title}");
            card.transform.parent = parent;
            card.transform.position = position;
            var comp = card.AddComponent<UI.TutorialCard>();
            var so = new SerializedObject(comp);
            so.FindProperty("title").stringValue = title;
            so.FindProperty("description").stringValue = description;
            so.ApplyModifiedProperties();
        }

        private static GameObject CreateSocket(string name, Transform parent, Vector3 localPos,
            Vector3 forward, SocketDirection dir = SocketDirection.Bidirectional)
        {
            var socket = new GameObject(name);
            socket.transform.parent = parent;
            socket.transform.localPosition = localPos;
            socket.transform.localRotation = Quaternion.LookRotation(forward, Vector3.up);
            var comp = socket.AddComponent<ConnectionSocket>();

            var so = new SerializedObject(comp);
            so.FindProperty("direction").enumValueIndex = (int)dir;
            so.ApplyModifiedProperties();

            return socket;
        }

        private static void SetPieceFields(PieceDefinition piece, Core.PieceType type,
            bool canCarrySlime, float emptyMass, float fullMass)
        {
            var so = new SerializedObject(piece);
            so.FindProperty("pieceType").enumValueIndex = (int)type;
            so.FindProperty("canCarrySlime").boolValue = canCarrySlime;
            so.FindProperty("emptyMass").floatValue = emptyMass;
            so.FindProperty("fullMass").floatValue = fullMass;
            so.FindProperty("capacity").floatValue = 1f;
            so.ApplyModifiedProperties();
        }

        private static void CreateAnchorPillar(string name, Vector3 position, float height,
            Material mat, Transform parent)
        {
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = name;
            pillar.transform.position = position + new Vector3(0f, height * 0.5f, 0f);
            pillar.transform.localScale = new Vector3(0.8f, height, 0.8f);
            pillar.transform.parent = parent;
            if (mat) pillar.GetComponent<Renderer>().sharedMaterial = mat;
            pillar.isStatic = true;

            // Top surface for placing pieces
            var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = name + "_Top";
            top.transform.position = position + new Vector3(0f, height + 0.05f, 0f);
            top.transform.localScale = new Vector3(1.2f, 0.1f, 1.2f);
            top.transform.parent = parent;
            if (mat) top.GetComponent<Renderer>().sharedMaterial = mat;
            top.isStatic = true;
        }

        private static void CreateFolder(string path)
        {
            if (!AssetDatabase.IsValidFolder(path))
            {
                string parentFolder = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
                string newFolder = System.IO.Path.GetFileName(path);
                AssetDatabase.CreateFolder(parentFolder, newFolder);
            }
        }

        private static void CreateLitMaterial(string path, Color color, float smoothness,
            float emissionIntensity, bool transparent = false)
        {
            // Find URP Lit shader
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null)
                litShader = Shader.Find("Standard"); // Fallback

            var mat = new Material(litShader);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);

            if (emissionIntensity > 0f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", color * emissionIntensity);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }

            if (transparent)
            {
                mat.SetFloat("_Surface", 1f); // Transparent
                mat.SetFloat("_Blend", 0f); // Alpha
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.renderQueue = 3000;
            }

            AssetDatabase.CreateAsset(mat, path);
        }

        private static void SavePrefab(GameObject obj, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(obj, path);
            Object.DestroyImmediate(obj);
        }
    }
}
