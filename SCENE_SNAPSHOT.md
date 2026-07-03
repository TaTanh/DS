# Scene Snapshot: Level 3
Generated: 7/3/2026 8:33:51 PM

## Hierarchy + Components + Layers
```
► Core  layer=Default
  ► Main Camera  layer=Default tag=MainCamera
    [Camera]
    [AudioListener]
    [UniversalAdditionalCameraData]
    [CameraController]
  ► UICanvas  layer=UI
    [Canvas]
    [CanvasScaler]
    [GraphicRaycaster]
    [UIManager]
    ► EventSystem  layer=Default
      [EventSystem]
      [InputSystemUIInputModule]
    ► Healthbar  layer=UI
      [Healthbar]
      ► HealthbarTotal  layer=UI
        [CanvasRenderer]
        [Image]
      ► HealthbarCurrent  layer=UI
        [CanvasRenderer]
        [Image]
    ► ScreamMeter  layer=Default
      [CanvasGroup]
      [ScreamMeterUI]
      ► Outer  layer=Default
        [CanvasRenderer]
        [Image]
      ► Inner  layer=Default
        [CanvasRenderer]
        [Image]
        ► BarFill  layer=Default
          [CanvasRenderer]
          [Image]
        ► Separator1  layer=Default
          [CanvasRenderer]
          [Image]
        ► Separator2  layer=Default
          [CanvasRenderer]
          [Image]
        ► Separator3  layer=Default
          [CanvasRenderer]
          [Image]
        ► Separator4  layer=Default
          [CanvasRenderer]
          [Image]
      ► MicLabel  layer=Default
        [CanvasRenderer]
        [Image]
        ► Label  layer=Default
          [CanvasRenderer]
          [Text]
      ► PercentLabel  layer=Default
        [CanvasRenderer]
        [Image]
        ► Text  layer=Default
          [CanvasRenderer]
          [Text]
    ► GameOverScreen [INACTIVE]  layer=UI
      ► Background  layer=UI
        [CanvasRenderer]
        [Image]
      ► Ded  layer=UI
        [CanvasRenderer]
        [Text]
        [Shadow]
      ► Options  layer=UI
        ► Restart  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
        ► MainMenu  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
        ► Quit  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
      ► SelectionArrow  layer=UI
        [CanvasRenderer]
        [Image]
        [SelectionArrow]
    ► PauseUI [INACTIVE]  layer=UI
      ► Background  layer=UI
        [CanvasRenderer]
        [Image]
      ► Ded  layer=UI
        [CanvasRenderer]
        [Text]
        [Shadow]
      ► Options  layer=UI
        ► Resume  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
        ► Restart  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
        ► Volume  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
          [VolumeText]
        ► Music  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
          [VolumeText]
        ► MainMenu  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
        ► Quit  layer=UI
          [CanvasRenderer]
          [Text]
          [Shadow]
          [Button]
      ► SelectionArrow  layer=UI
        [CanvasRenderer]
        [Image]
        [SelectionArrow]
  ► SoundManager  layer=Default
    [AudioSource]
    [SoundManager]
    ► MusicSource  layer=Default
      [AudioSource]
  ► LoadingManager  layer=Default
    [LoadingManager]
  ► Global Light 2D  layer=Default
    [Light2D]
► =====Player=====  layer=Default
► Player  layer=Player tag=Player
  [SpriteRenderer sortingLayer=Player order=1]
  [Rigidbody2D bodyType=Dynamic]
  [BoxCollider2D trigger=False]
  [Animator]
  [PlayerMovement]
  [PlayerAttack]
  [Health]
  [PlayerRespawn]
  [HighJumpDeath]
  [MicrophoneCharger]
  ► FirePoint  layer=Player
► BulletHolder  layer=Default
  ► Bullet [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (1) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (2) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (3) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (4) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (5) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (6) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (7) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (8) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
  ► Bullet (9) [INACTIVE]  layer=Default
    [SpriteRenderer sortingLayer=Player order=2]
    [Rigidbody2D bodyType=Dynamic]
    [BoxCollider2D trigger=True]
    [Animator]
    [Projectile]
► =====Level=====  layer=Default
► Level  layer=Default
  ► Room1  layer=Default
    [Room]
    ► Ground  layer=Ground tag=Ground
      [BoxCollider2D trigger=False]
      ► Ground1  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (10)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (11)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (18)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (32)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (388)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (42)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (389)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (60)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (390)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (66)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (391)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (89)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (38)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (392)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (43)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (46)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (29)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (33)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (393)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (58)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (394)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (59)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (395)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (67)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (63)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (396)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (68)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (61)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (397)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (69)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (64)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (398)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (70)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (62)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (399)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (71)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (400)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (65)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (401)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (72)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (44)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (402)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (39)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (403)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (45)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (47)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (41)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (404)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (23)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (405)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (406)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (24)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (407)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (408)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (25)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (409)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (82)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (103)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (410)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (74)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (411)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (83)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (104)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (412)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (80)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (413)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (84)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (105)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (414)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (81)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (415)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (106)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (416)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (98)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (417)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (107)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (99)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (418)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (108)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (100)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (419)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (109)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (101)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (420)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (110)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (85)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (111)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (421)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (48)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (422)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (86)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (112)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (423)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (75)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (424)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (87)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (113)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (425)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (50)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (88)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (426)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (114)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (427)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (76)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (428)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (115)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (429)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (52)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (430)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (90)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (431)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (116)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (432)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (54)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (433)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (128)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (434)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (26)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (73)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (435)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (28)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (436)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (27)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (437)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (91)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (117)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (438)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (77)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (439)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (118)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (92)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (119)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (440)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (49)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (441)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (93)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (120)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (442)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (78)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (443)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (121)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (94)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (122)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (444)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (51)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (445)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (95)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (446)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (123)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (447)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (79)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (448)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (124)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (102)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (449)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (125)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (96)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (126)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (450)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (53)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (451)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (97)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (452)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (127)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (453)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (55)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (454)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (19)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (34)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (455)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (57)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (456)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (30)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (35)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (457)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (22)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (21)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (20)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (36)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (458)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (40)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (459)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (31)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (37)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (460)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (56)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (461)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (12)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (462)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (13)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (463)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (14)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (464)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (15)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (465)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (16)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (466)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (17)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (467)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (1)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (2)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (3)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (468)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (4)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (469)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (5)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (470)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (6)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (471)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (7)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (472)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (8)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (473)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (9)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (474)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
    ► WallLeft  layer=Ground tag=Ground
      ► Rock1  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (3)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (2)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (4)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (5)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (7)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (8)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (6)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (11)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (12)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (13)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (14)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (1)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (15)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
    ► Door  layer=Default
      [BoxCollider2D trigger=True]
      [Rigidbody2D bodyType=Kinematic]
      [Door]
  ► Room2  layer=Default
    [Room]
    ► Ground  layer=Ground tag=Ground
      [BoxCollider2D trigger=False]
      ► Ground1  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (10)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (11)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (18)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (32)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (388)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (42)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (389)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (60)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (390)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (66)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (391)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (89)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (38)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (392)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (43)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (46)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (29)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (33)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (393)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (58)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (394)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (59)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (395)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (67)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (63)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (396)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (68)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (61)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (397)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (69)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (64)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (398)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (70)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (62)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (399)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (71)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (400)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (65)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (401)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (72)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (44)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (402)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (39)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (403)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (45)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (47)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (41)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (404)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (23)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (405)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (406)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (24)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (407)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (408)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (25)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (409)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (82)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (103)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (410)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (74)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (411)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (83)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (104)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (412)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (80)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (413)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (84)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (105)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (414)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (81)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (415)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (106)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (416)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (98)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (417)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (107)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (99)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (418)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (108)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (100)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (419)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (109)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (420)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (110)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (85)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (111)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (421)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (48)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (422)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (86)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (112)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (423)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (75)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (424)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (87)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (113)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (425)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (50)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (88)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (426)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (114)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (427)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (76)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (428)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (115)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (429)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (52)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (430)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (90)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (431)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (116)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (432)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (433)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (434)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (26)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (435)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (28)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (436)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (27)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (437)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (91)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (117)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (438)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (77)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (439)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (118)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (92)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (119)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (440)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (49)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (441)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (93)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (120)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (442)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (78)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (443)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (121)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (94)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (122)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (444)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (51)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (445)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (95)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (446)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (123)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (447)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (79)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (448)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (124)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (449)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (125)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (96)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (126)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (450)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (53)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (451)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (97)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (452)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (127)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (453)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (454)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (19)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (34)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (455)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (57)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (456)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (30)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (35)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (457)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (22)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (21)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (20)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (36)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (458)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (40)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (459)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (31)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (37)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (460)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (56)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (461)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (12)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (462)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (13)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (463)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (14)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (464)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (15)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (465)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (16)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (466)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (467)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (1)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (2)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (3)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (468)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (4)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (469)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (5)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (470)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (6)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (471)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (7)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (472)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (8)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (473)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (9)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
      ► Ground1 (474)  layer=Ground tag=Ground
        [SpriteRenderer sortingLayer=Ground order=3]
    ► WallLeft  layer=Ground tag=Ground
      ► Rock1  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (3)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (2)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (4)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (5)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (9)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (7)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (8)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (6)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (10)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (1)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
      ► Rock1 (15)  layer=Ground
        [SpriteRenderer sortingLayer=Foreground order=3]
        [BoxCollider2D trigger=False]
    ► Door  layer=Default
      [BoxCollider2D trigger=True]
      [Rigidbody2D bodyType=Kinematic]
      [Door]
      [LevelExit]
► Stars  layer=Default
  [SpriteRenderer sortingLayer=Stars order=0]
  ► Stars (1)  layer=Default
    [SpriteRenderer sortingLayer=Stars order=0]
  ► Stars (2)  layer=Default
    [SpriteRenderer sortingLayer=Background order=0]
  ► Stars (5)  layer=Default
    [SpriteRenderer sortingLayer=Background order=0]
  ► Stars (3)  layer=Default
    [SpriteRenderer sortingLayer=Background order=0]
  ► Stars (4)  layer=Default
    [SpriteRenderer sortingLayer=Stars order=0]
► Background  layer=Default
  [SpriteRenderer sortingLayer=Background order=0]
  ► Background (6)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
  ► Background (3)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
  ► Background (2)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
  ► Background (7)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
  ► Background (4)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
  ► Background (1)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
  ► Background (8)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
  ► Background (5)  layer=Default
    [SpriteRenderer sortingLayer=Default order=0]
► Parallax  layer=Default
  ► Moon  layer=Default
    ► Moon1  layer=Default
      [SpriteRenderer sortingLayer=Mountains order=0]
    ► Moon1 (1)  layer=Default
      [SpriteRenderer sortingLayer=Foreground order=0]
    ► Moon1 (2)  layer=Default
      [SpriteRenderer sortingLayer=SmallMount order=0]
    ► Moon1 (3)  layer=Default
      [SpriteRenderer sortingLayer=SmallMount order=0]
  ► Moon (1)  layer=Default
    ► Moon1  layer=Default
      [SpriteRenderer sortingLayer=Mountains order=0]
    ► Moon1 (1)  layer=Default
      [SpriteRenderer sortingLayer=Foreground order=0]
    ► Moon1 (2)  layer=Default
      [SpriteRenderer sortingLayer=Mountains order=0]
    ► Moon1 (3)  layer=Default
      [SpriteRenderer sortingLayer=<unknown layer> order=0]
  ► Moon (2)  layer=Default
    ► Moon1  layer=Default
      [SpriteRenderer sortingLayer=Mountains order=0]
    ► Moon1 (1)  layer=Default
      [SpriteRenderer sortingLayer=Foreground order=0]
    ► Moon1 (2)  layer=Default
      [SpriteRenderer sortingLayer=SmallMount order=0]
    ► Moon1 (3)  layer=Default
      [SpriteRenderer sortingLayer=SmallMount order=0]
► Grid  layer=Default
  [Grid]
  ► Ground  layer=Ground
    [Tilemap]
    [TilemapRenderer]
    [TilemapCollider2D trigger=False]
    [Rigidbody2D bodyType=Static]
    [CompositeCollider2D trigger=False]
  ► Topground  layer=Default
    [Tilemap]
    [TilemapRenderer]
  ► Platform  layer=Ground
    [Tilemap]
    [TilemapRenderer]
    [PlatformEffector2D]
    [TilemapCollider2D trigger=False]
    [Rigidbody2D bodyType=Static]
    [CompositeCollider2D trigger=False]
► Spike  layer=Enemy
  [EnemyDamage]
  [BoxCollider2D trigger=True]
  ► Individual Spike_0  layer=Default
    [SpriteRenderer sortingLayer=Foreground order=0]
  ► Individual Spike_0 (4)  layer=Default
    [SpriteRenderer sortingLayer=Foreground order=0]
  ► Individual Spike_0 (5)  layer=Default
    [SpriteRenderer sortingLayer=Foreground order=0]
  ► Individual Spike_0 (1)  layer=Default
    [SpriteRenderer sortingLayer=Foreground order=0]
  ► Individual Spike_0 (2)  layer=Default
    [SpriteRenderer sortingLayer=Foreground order=0]
  ► Individual Spike_0 (3)  layer=Default
    [SpriteRenderer sortingLayer=Foreground order=0]
```
