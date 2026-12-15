using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Vision
{
    /// <summary>
    /// XYRZ 四轴贴合机 3D 仿真（吸嘴在上吸住物料，相机在下方向上拍）。
    /// 公开方法与 Axis3DView 一致，可直接替换类型名切换模型。
    /// </summary>
    public sealed class Gantry4AxisViewModel : UserControl
    {
        // ================= 真实物理行程 =================
        // 行程铺满机台：机台宽 768mm、深 540mm，左右各留 16mm、前后各留 10mm
        // 这样行程中心 = 机台中心 = (368, 260)，下相机自然装在机台正中
        private double _xMin = 0, _xMax = 736;
        private double _yMin = 0, _yMax = 520;
        private double _zMin = 0, _zMax = 250;      // Z=0 即取放料高度（不能靠降台面凑高度，浪费 CT）
        private double _rMin = -180, _rMax = 180;

        private double _curX, _curY, _curZ, _curR;
        private double _tgtX, _tgtY, _tgtZ, _tgtR;
        private readonly Timer _timer;

        public bool SmoothMotion { get; set; }
        public double MoveSpeed { get; set; }

        public double CurrentX { get { return _curX; } }
        public double CurrentY { get { return _curY; } }
        public double CurrentZ { get { return _curZ; } }
        public double CurrentR { get { return _curR; } }

        public bool IsMoving { get { return _timer.Enabled; } }
        public bool IsInPosition
        {
            get
            {
                return !_timer.Enabled
                       && Math.Abs(_curX - _tgtX) < 1e-6
                       && Math.Abs(_curY - _tgtY) < 1e-6
                       && Math.Abs(_curZ - _tgtZ) < 1e-6
                       && Math.Abs(_curR - _tgtR) < 1e-6;
            }
        }

        // ================= 模型空间（1 模型单位 = 2mm） =================
        private const double MM2U = 0.5;
        private const double MW = 400;      // 机台加宽（原 332）
        private const double MD = 280;      // 机台加深（原 220）

        private const double BASE_T = 10;
        private const double CAM_LENS_TOP = 44;    // 镜头上端 88mm（原 68，抬高 20mm）
        private const double ZTIP0 = 120;       // Z=0 时吸嘴尖端 240mm
        private const double NOZ_LEN = 10;
        private const double PLATE_T = 6;
        private const double MOTOR_H = 18;
        private const double MOTOR_R = 14;
        private const double PLATE_R = 15;

        private const double FRAME_H = 300;     // 机架 600mm（加高）
        private const double RAIL_TOP = FRAME_H + 8;
        private const double BEAM_Z = RAIL_TOP + 18;
        private const double MAXZ = 360;

        // 物料 / 吸嘴（mm）——物料要能完全盖住三个吸嘴
        private const double R_NOZ_MM = 26.0;
        private const double PART_W = 70.0, PART_D = 58.0, PART_H = 1.5;

        // ===== 放料平台（机台右侧）=====
        private const double PLACE_X = 520.0;      // 取料台外移（原 480），远离四轴
        private const double PLACE_Y = 200.0;      // 标准放料位中心 Y
        private const double PLACE_W = 120.0;      // 台面宽
        private const double PLACE_D = 100.0;      // 台面深
        private const double PLACE_TOP = 238.5;    // 台面高度（Z=0 时吸嘴刚好触到物料顶面）

        // ===== 放料平台（机台左侧，被贴合产品2）=====
        private const double STAGE_X = 105.0;      // 放料台外移（原 150），远离四轴
        private const double STAGE_Y = 200.0;      // 放料台中心 Y
        private const double STAGE_W = 190.0;      // 台面宽（右侧留出让开下相机视野）
        private const double STAGE_D = 170.0;      // 台面深
        private const double STAGE_TOP = 235.0;    // 台面高度（+产品3 = 238，与取料台同高）

        private const double PROD_W = 150.0, PROD_D = 110.0, PROD_H = 3.0;   // 产品2

        // 标定片（棋盘格 + 二维码）
        private const double CAL_W = 100.0, CAL_D = 80.0, CAL_H = 2.0;
        private const int CAL_NX = 8, CAL_NY = 6;

        // 上相机（俯视放料台，高度高于四轴）
        // 同样 1" 靶面 2000 万像素，35mm 镜头，工作距离 510mm，F/8
        private const double UCAM_X = 105.0, UCAM_Y = 200.0;   // 跟随放料台
        private const double UCAM_LENS_Z = 748.0;
        private const double UCAM_FOCAL = 35.0;
        private const double UCAM_SENSOR = 13.2;
        private const double F_NUMBER_UPPER = 8.0;

        // ===== 下相机光学（真实器件参数）=====
        // 1" 靶面 2000 万像素（5120×3840），像元 13.2/5120 = 2.58µm
        // 25mm 工业镜头，工作距离 172mm（吸嘴在 Z=0 时工件到镜头），F/8
        private const double SENSOR_W_MM = 13.2;
        private const double FOCAL_MM = 22.0;      // 22mm（镜头抬高后 WD 152mm，视野仍 91mm）
        private const double F_NUMBER_LOWER = 8.0;
        private const double CAM_Z_MM = CAM_LENS_TOP / MM2U;

        // ================= 轨道相机 =================
        private double _yaw = Math.PI * 45.0 / 180.0;
        private double _pitch = Math.PI * 22.0 / 180.0;
        private double _zoom = 1.0;
        private readonly double[] _target = new double[3];
        private double _rx, _ry, _rz, _ux, _uy, _uz, _dx, _dy, _dz;
        private float _scale = 1f;
        private PointF _org;
        private float _fitScale;
        private const double Lx = 0.350, Ly = -0.451, Lz = 0.821;

        // ================= 配色 =================
        private static readonly Color C_BgTop = Color.FromArgb(22, 26, 33);
        private static readonly Color C_BgBot = Color.FromArgb(8, 10, 13);
        private static readonly Color C_FloorA = Color.FromArgb(58, 30, 42, 55);
        private static readonly Color C_FloorB = Color.FromArgb(104, 46, 64, 84);

        private static readonly Color C_Frame = Color.FromArgb(236, 182, 30);
        private static readonly Color C_FrameDark = Color.FromArgb(188, 140, 18);
        private static readonly Color C_Rail = Color.FromArgb(178, 188, 200);
        private static readonly Color C_Head = Color.FromArgb(34, 40, 46);
        private static readonly Color C_HeadTop = Color.FromArgb(228, 234, 240);
        private static readonly Color C_Column = Color.FromArgb(128, 138, 148);
        private static readonly Color C_Motor = Color.FromArgb(18, 20, 23);
        private static readonly Color C_Nozzle = Color.FromArgb(206, 212, 220);
        private static readonly Color C_NozzleTip = Color.FromArgb(120, 128, 138);
        private static readonly Color C_Index = Color.FromArgb(225, 64, 58);

        private static readonly Color C_BasePlate = Color.FromArgb(20, 24, 29);
        private static readonly Color C_BaseEdge = Color.FromArgb(44, 52, 60);
        private static readonly Color C_Cable = Color.FromArgb(32, 37, 43);

        private static readonly Color C_CamBody = Color.FromArgb(26, 30, 36);
        private static readonly Color C_CamLens = Color.FromArgb(16, 18, 21);
        private static readonly Color C_CamRing = Color.FromArgb(150, 158, 170);
        private static readonly Color C_CamGlass = Color.FromArgb(40, 120, 150);
        private static readonly Color C_RingLight = Color.FromArgb(236, 240, 210);
        private static readonly Color C_Led = Color.FromArgb(255, 252, 235);

        private static readonly Color C_Workpiece = Color.FromArgb(200, 180, 100);
        private static readonly Color C_PartMark = Color.FromArgb(80, 128, 226);

        // 放料平台 / 标准 mark
        private static readonly Color C_PlaceBody = Color.FromArgb(46, 52, 60);
        private static readonly Color C_PlaceTop = Color.FromArgb(96, 104, 116);
        private static readonly Color C_Mark = Color.FromArgb(120, 210, 250);

        // 放料台 / 产品2 / 标定片 / 上相机
        private static readonly Color C_Product = Color.FromArgb(46, 92, 62);
        private static readonly Color C_CalPlate = Color.FromArgb(238, 238, 238);
        private static readonly Color C_CalDark = Color.FromArgb(28, 28, 30);
        private static readonly Color C_UCam = Color.FromArgb(40, 44, 52);

        private static readonly Color C_X = Color.FromArgb(255, 107, 107);
        private static readonly Color C_Y = Color.FromArgb(74, 222, 128);
        private static readonly Color C_Z = Color.FromArgb(96, 165, 250);
        private static readonly Color C_R = Color.FromArgb(196, 148, 255);
        private static readonly Color C_Text = Color.FromArgb(150, 172, 194);
        private static readonly Color C_TextDim = Color.FromArgb(92, 112, 132);

        private readonly Dictionary<int, SolidBrush> _brushes = new Dictionary<int, SolidBrush>();
        private readonly Dictionary<int, Pen> _pens = new Dictionary<int, Pen>();
        private readonly List<Face> _faces = new List<Face>();

        private readonly Font _fLabel = new Font("Consolas", 8f, FontStyle.Bold);
        private readonly Font _fValue = new Font("Consolas", 11f, FontStyle.Bold);
        private readonly Font _fTiny = new Font("Consolas", 7.5f);
        private readonly Font _fHint = new Font("Consolas", 7.5f);
        private readonly Font _fCamBtn = new Font("Microsoft YaHei", 8f, FontStyle.Bold);

        private bool _dragging;
        private Point _lastMouse;
        private MouseButtons _dragButton;

        // ================= 按钮 / 事件 =================
        private Button _btnLive;
        private Button _btnSingle;
        private Button _btnRandom;
        private Button _btnVacOn;
        private Button _btnVacOff;
        private Button _btnPartReset;
        private Button _btnProdRand;
        private Button _btnProdReset;
        private Button _btnCal;
        private Button _btnCalPos;
        private Button _btnUCam;
        private Timer _camTimer;
        public bool IsLiveCapture { get; private set; }
        public event Action<Bitmap> OnCameraFrameUpdated;

        // ================= 随机放置误差 =================
        public double PartOffsetX = 0;
        public double PartOffsetY = 0;
        public double PartRotationDeg = 0;
        public double RandomRangeX = 3;
        public double RandomRangeY = 3;
        public double RandomRangeR = 3;

        // ================= 相机姿态 =================
        public double CamUx = 1, CamUy = 0;
        public double CamVx = 0, CamVy = 1;

        /// <summary>
        /// 图像垂直翻转。仰视相机拍出来的画面是镜像的（世界 +θ 在图像里表现为 −θ）。
        /// 置 true 后图像变为俯视方向，视觉测角符号与机构 R 一致。
        /// </summary>
        // 真实情况：下相机从下往上看，图像相对上相机（俯视）是镜像的。
        // 默认 true = 与上相机方向不同；如要与旧版一致可置 false。
        public bool ImageFlipV = false;   // 与最初版本一致：工件图不镜像（蓝色方向标记在上方）

        /// <summary>
        /// 上相机图像是否镜像。两台相机面对面安装时（一台俯视、一台仰视），
        /// 同一目标的图像方向相反；真机到底镜像不镜像，由 9 点标定结果决定，这里可单独切换。
        /// </summary>
        public bool UpperImageFlipV = true;

        /// <summary>
        /// 下相机是否按远心镜头成像（默认 true）。
        /// 远心：工件在景深内移动时图像尺寸不变、无透视误差，对位机常用；
        /// 置 false 则按普通镜头 s = f/(Z-camZ)，近大远小。
        /// </summary>
        public bool LowerTelecentric = true;

        private bool _teleOn;
        private double _teleWD = 172.0;

        // ===== 镜头径向畸变（真实 FA 镜头 0.1%~1%）=====
        // r 为归一化半径（1 = 画幅半对角）：r' = r·(1 + k1·r²)
        // k1 < 0 桶形（广角常见）；k1 > 0 枕形（长焦常见）
        /// <summary>下相机一阶畸变系数（-0.003 ≈ 边缘 0.3%）。</summary>
        public double LowerDistortionK1 = -0.003;
        /// <summary>上相机一阶畸变系数。</summary>
        public double UpperDistortionK1 = 0.002;

        private double _distK1;        // 当前取图相机使用的畸变系数
        private double _distHalfDiag = 1.0;   // 画幅半对角（像素）

        // ===== 离焦模糊（景深之外变糊）=====
        /// <summary>是否按景深模拟离焦模糊（默认开启）。</summary>
        public bool EnableDefocusBlur = true;

        public double WorkCenterX = double.NaN;
        public double WorkCenterY = double.NaN;

        private double WCX { get { return double.IsNaN(WorkCenterX) ? (_xMin + _xMax) * 0.5 : WorkCenterX; } }
        private double WCY { get { return double.IsNaN(WorkCenterY) ? (_yMin + _yMax) * 0.5 : WorkCenterY; } }

        public bool IsPartInView { get; private set; }

        // 下相机：2000 万像素（5120×3840），4:3
        public int CaptureWidth = 5120;
        public int CaptureHeight = 3840;

        // 实时预览用较小分辨率（20MP 一帧约 1.7s，预览会卡界面）
        public int LiveCaptureWidth = 1280;
        public int LiveCaptureHeight = 960;

        private double _camX, _camY, _camZ, _fPx, _pcx, _pcy;
        private int _imgW, _imgH;
        private readonly Random _camRnd = new Random();
        private readonly Random _rand = new Random();

        // ===== 产品2 / 标定片状态 =====
        private double _prodOffX, _prodOffY, _prodOffR;      // 产品2 偏差
        private bool _calPlaced;                              // 标定片在放料台上
        private bool _calHeld;                                // 标定片被吸住
        private double _calX, _calY, _calZ, _calR;            // 标定片当前位姿
        private double _calRelX, _calRelY, _calRelR;          // 标定片相对吸嘴偏移

        /// <summary>产品2 当前偏差（mm/deg）。</summary>
        public double ProdOffsetX { get { return _prodOffX; } }
        public double ProdOffsetY { get { return _prodOffY; } }
        public double ProdOffsetR { get { return _prodOffR; } }
        /// <summary>标定片是否在放料台上。</summary>
        public bool CalPlatePlaced { get { return _calPlaced; } }
        /// <summary>标定片是否被吸嘴吸住。</summary>
        public bool CalPlateHeld { get { return _calHeld; } }

        /// <summary>上相机帧事件（与下相机独立）。</summary>
        public event Action<Bitmap> OnUpperCameraFrameUpdated;

        // 上相机：与下相机一致，2000 万像素（5120×3840），4:3
        public int UpperCaptureWidth = 5120;
        public int UpperCaptureHeight = 3840;

        /// <summary>下相机在工件平面的每像素物理尺寸（mm/px，Z 最低位时）。</summary>
        public double LowerMMPerPixel
        {
            get { return SENSOR_W_MM / CaptureWidth * (ZTipMM(_zMin) - CAM_Z_MM) / FOCAL_MM; }
        }

        /// <summary>上相机在产品平面的每像素物理尺寸（mm/px）。</summary>
        public double UpperMMPerPixel
        {
            get { return UCAM_SENSOR / UpperCaptureWidth * (UCAM_LENS_Z - (STAGE_TOP + PROD_H)) / UCAM_FOCAL; }
        }

        /// <summary>下相机视野宽度（mm，Z 最低位时）。</summary>
        public double LowerFovMM { get { return CaptureWidth * LowerMMPerPixel; } }

        /// <summary>上相机视野宽度（mm）。</summary>
        public double UpperFovMM { get { return UpperCaptureWidth * UpperMMPerPixel; } }

        /// <summary>下相机像元尺寸（µm）。</summary>
        public double LowerPixelPitchUM { get { return SENSOR_W_MM / CaptureWidth * 1000.0; } }

        /// <summary>上相机像元尺寸（µm）。</summary>
        public double UpperPixelPitchUM { get { return UCAM_SENSOR / UpperCaptureWidth * 1000.0; } }

        /// <summary>下相机景深（mm，F/8、允许弥散圆 2 像元）。</summary>
        public double LowerDOFMM
        {
            get
            {
                double m = SENSOR_W_MM / LowerFovMM;
                return 2.0 * F_NUMBER_LOWER * (2.0 * SENSOR_W_MM / CaptureWidth) * (1.0 + m) / (m * m);
            }
        }

        /// <summary>上相机景深（mm，F/8、允许弥散圆 2 像元）。</summary>
        public double UpperDOFMM
        {
            get
            {
                double m = UCAM_SENSOR / UpperFovMM;
                return 2.0 * F_NUMBER_UPPER * (2.0 * UCAM_SENSOR / UpperCaptureWidth) * (1.0 + m) / (m * m);
            }
        }

        private double _partCx, _partCy, _partAng, _partZmm;

        // ===== 取放料状态 =====
        private bool _partHeld;                                  // 物料是否被吸嘴吸住
        private double _relX, _relY, _relR;                      // 吸住时物料相对吸嘴的偏移
        private double _partSX, _partSY, _partSR, _partSZ;        // 物料在平台上时的位姿
        private double _lastHeadX, _lastHeadY;                    // 上一帧吸嘴位置（用于推动物料）
        private bool _wasPressing;                                // 上一帧是否已压在物料上

        /// <summary>吸气状态。</summary>
        public bool VacuumOn { get; private set; }
        /// <summary>物料当前是否被吸嘴吸住。</summary>
        public bool PartHeld { get { return _partHeld; } }
        /// <summary>当前位置是否可以吸取（触到工件1 或 标定片）。</summary>
        public bool CanPick { get { return !_partHeld && !_calHeld && (IsTouchingPart() || IsTouchingCal()); } }
        /// <summary>标准放料位。</summary>
        public double StdPlaceX { get { return PLACE_X; } }
        public double StdPlaceY { get { return PLACE_Y; } }

        /// <summary>物料当前世界角（= 物料长边/上边缘方向，deg）</summary>
        public double PartAngle { get { return _partHeld ? _curR + _relR : _partSR; } }

        /// <summary>是否启用"碰撞推动"：吸嘴压到物料后横向移动会把物料顶走（默认关闭）。</summary>
        public bool EnableCollisionPush = false;

        public Gantry4AxisViewModel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = C_BgBot;
            Font = new Font("Microsoft YaHei", 9f);
            SmoothMotion = true;
            MoveSpeed = 9.0;

            _target[0] = MW * 0.5;
            _target[1] = MD * 0.5;
            _target[2] = BEAM_Z * 0.5;

            // 物料默认放在标准放料位
            _partSX = PLACE_X; _partSY = PLACE_Y; _partSR = 0; _partSZ = PLACE_TOP;

            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTimerTick;

            IsLiveCapture = true;
            InitCameraControls();
        }

        private void InitCameraControls()
        {
            _btnSingle = new Button
            {
                Text = "下相机单次",
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = _fCamBtn
            };
            _btnSingle.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 100);
            _btnSingle.Click += (s, e) =>
            {
                IsLiveCapture = false;
                _camTimer.Stop();
                TriggerCameraCapture();
            };
            this.Controls.Add(_btnSingle);

            _btnLive = new Button
            {
                Text = "下相机实时",
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(46, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = _fCamBtn
            };
            _btnLive.FlatAppearance.BorderColor = Color.FromArgb(80, 160, 100);
            _btnLive.Click += (s, e) =>
            {
                IsLiveCapture = true;
                _camTimer.Start();
                CapturePreview();
            };
            this.Controls.Add(_btnLive);

            _btnRandom = new Button
            {
                Text = "随机工件",
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(80, 80, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = _fCamBtn
            };
            _btnRandom.FlatAppearance.BorderColor = Color.FromArgb(120, 120, 180);
            _btnRandom.Click += (s, e) =>
            {
                RandomizePartPosition();
                TriggerCameraCapture();
            };
            this.Controls.Add(_btnRandom);

            // ===== 取放料按钮 =====
            _btnPartReset = new Button
            {
                Text = "工件重置",
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(70, 70, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = _fCamBtn
            };
            _btnPartReset.FlatAppearance.BorderColor = Color.FromArgb(110, 110, 160);
            _btnPartReset.Click += (s, e) => { ResetPartToStandard(); TriggerCameraCapture(); };
            this.Controls.Add(_btnPartReset);

            _btnVacOn = new Button
            {
                Text = "吸气打开",
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = _fCamBtn
            };
            _btnVacOn.FlatAppearance.BorderColor = Color.FromArgb(90, 150, 110);
            _btnVacOn.Click += (s, e) => { VacuumOnAction(); TriggerCameraCapture(); };
            this.Controls.Add(_btnVacOn);

            _btnVacOff = new Button
            {
                Text = "吸气关闭",
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = _fCamBtn
            };
            _btnVacOff.FlatAppearance.BorderColor = Color.FromArgb(160, 100, 100);
            _btnVacOff.Click += (s, e) => { VacuumOffAction(); TriggerCameraCapture(); };
            this.Controls.Add(_btnVacOff);

            _camTimer = new Timer { Interval = 100 };
            _camTimer.Tick += (s, e) => { if (IsLiveCapture) CapturePreview(); };
            _camTimer.Start();

            // ===== 产品2 / 标定片 / 上相机 =====
            _btnProdRand = MakeBtn("产品随机", Color.FromArgb(90, 80, 150));
            _btnProdRand.Click += (s, e) => { RandomizeProduct(); TriggerUpperCameraCapture(); };
            this.Controls.Add(_btnProdRand);

            _btnProdReset = MakeBtn("产品重置", Color.FromArgb(70, 70, 110));
            _btnProdReset.Click += (s, e) => { ResetProduct(); TriggerUpperCameraCapture(); };
            this.Controls.Add(_btnProdReset);

            _btnCal = MakeBtn("标定片", Color.FromArgb(60, 110, 130));
            _btnCal.Click += (s, e) => { ToggleCalPlate(); TriggerUpperCameraCapture(); };
            this.Controls.Add(_btnCal);

            // 标定片位置调节（弹窗改 X / Y / R，上相机图同步跟着动）
            _btnCalPos = MakeBtn("标定片位", Color.FromArgb(120, 96, 60));
            _btnCalPos.Click += (s, e) => { ShowCalPlaceDialog(); };
            this.Controls.Add(_btnCalPos);

            _btnUCam = MakeBtn("上相机单次", Color.FromArgb(46, 120, 140));
            _btnUCam.Click += (s, e) => { TriggerUpperCameraCapture(); };
            this.Controls.Add(_btnUCam);
        }

        private Button MakeBtn(string text, Color back)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(80, 28),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = _fCamBtn
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(120, 120, 140);
            return b;
        }

        // ================= 标定片位置调节窗口 =================
        /// <summary>
        /// 标定片放置位置调节（调试用）：X / Y 偏移 + R 角度。
        /// 应用后标定片移到新位置，上相机重新取图，下相机的吸取判断也按新位置走。
        /// </summary>
        private void ShowCalPlaceDialog()
        {
            using (var dlg = new Form())
            {
                dlg.Text = "标定片放置位置（相对放料台中心）";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ClientSize = new Size(322, 208);
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ShowInTaskbar = false;
                dlg.Font = new Font("Microsoft YaHei", 9f);
                dlg.BackColor = Color.FromArgb(38, 42, 50);
                dlg.ForeColor = Color.FromArgb(220, 226, 234);

                var nx = MakeNum(-45, 45, CalPlaceOffsetX);
                var ny = MakeNum(-45, 45, CalPlaceOffsetY);
                var nr = MakeNum(-180, 180, CalPlaceOffsetR);

                AddNumRow(dlg, "X 偏移 (mm)", nx, 16, 14);
                AddNumRow(dlg, "Y 偏移 (mm)", ny, 16, 54);
                AddNumRow(dlg, "R 角度 (°)", nr, 16, 94);

                var tip = new Label
                {
                    Text = "放料台中心 (" + STAGE_X.ToString("0") + ", " + STAGE_Y.ToString("0") + ")，可调 ±45mm\n"
                         + "标定片 " + CAL_W.ToString("0") + "×" + CAL_D.ToString("0") + "mm；改完上相机图同步变化",
                    Location = new Point(16, 130),
                    Size = new Size(292, 36),
                    ForeColor = Color.FromArgb(140, 160, 180)
                };

                var ok = new Button
                {
                    Text = "应用",
                    DialogResult = DialogResult.OK,
                    Location = new Point(146, 170),
                    Size = new Size(76, 26),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(46, 120, 140),
                    ForeColor = Color.White
                };
                var cancel = new Button
                {
                    Text = "取消",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(230, 170),
                    Size = new Size(76, 26),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(70, 70, 78),
                    ForeColor = Color.White
                };

                dlg.Controls.Add(tip);
                dlg.Controls.Add(ok);
                dlg.Controls.Add(cancel);
                dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    CalPlaceOffsetX = (double)nx.Value;
                    CalPlaceOffsetY = (double)ny.Value;
                    CalPlaceOffsetR = (double)nr.Value;
                    PlaceCalPlate();                 // 按新位置摆到放料台上
                    TriggerUpperCameraCapture();      // 上相机重新取图（图里标定片跟着动）
                    Invalidate();                     // 3D 视图重画
                }
            }
        }

        private static NumericUpDown MakeNum(double min, double max, double val)
        {
            if (val < min) val = min;
            if (val > max) val = max;
            return new NumericUpDown
            {
                Minimum = (decimal)min,
                Maximum = (decimal)max,
                DecimalPlaces = 1,
                Increment = 1m,
                Value = (decimal)val,
                TextAlign = HorizontalAlignment.Right,
                BackColor = Color.FromArgb(52, 58, 68),
                ForeColor = Color.FromArgb(226, 232, 240),
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(110, 24)
            };
        }

        private static void AddNumRow(Form dlg, string text, NumericUpDown num, int x, int y)
        {
            var lb = new Label
            {
                Text = text,
                Location = new Point(x, y + 3),
                Size = new Size(120, 22),
                ForeColor = Color.FromArgb(200, 210, 220)
            };
            num.Location = new Point(x + 124, y);
            dlg.Controls.Add(lb);
            dlg.Controls.Add(num);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            _fitScale = 0f;

            if (_btnSingle != null && _btnLive != null && _btnRandom != null)
            {
                int margin = 40;
                int rowY = this.Height - _btnSingle.Height - margin;

                // 第一排：下相机单次 / 下相机实时 / 上相机单次
                if (_btnUCam != null)
                {
                    _btnUCam.Location = new Point(this.Width - _btnUCam.Width - margin, rowY);
                    _btnLive.Location = new Point(_btnUCam.Left - 8 - _btnLive.Width, rowY);
                    _btnSingle.Location = new Point(_btnLive.Left - 8 - _btnSingle.Width, rowY);
                }

                // 第二排：吸气关闭 / 吸气打开 / 工件重置
                if (_btnVacOn != null && _btnVacOff != null && _btnPartReset != null)
                {
                    int y2 = rowY - 34;
                    _btnVacOff.Location = new Point(this.Width - _btnVacOff.Width - margin, y2);
                    _btnVacOn.Location = new Point(_btnVacOff.Left - 8 - _btnVacOn.Width, y2);
                    _btnPartReset.Location = new Point(_btnVacOn.Left - 8 - _btnPartReset.Width, y2);
                }

                // 第三排：产品重置 / 产品随机 / 随机工件 / 标定片 / 标定片位
                if (_btnProdRand != null && _btnProdReset != null && _btnCal != null)
                {
                    int y3 = rowY - 68;
                    _btnProdReset.Location = new Point(this.Width - _btnProdReset.Width - margin, y3);
                    _btnProdRand.Location = new Point(_btnProdReset.Left - 8 - _btnProdRand.Width, y3);
                    _btnRandom.Location = new Point(_btnProdRand.Left - 8 - _btnRandom.Width, y3);
                    _btnCal.Location = new Point(_btnRandom.Left - 8 - _btnCal.Width, y3);
                    if (_btnCalPos != null)
                        _btnCalPos.Location = new Point(_btnCal.Left - 8 - _btnCalPos.Width, y3);
                }
            }
            Invalidate();
        }

        public void SetRandomPartRange(double xRangeMM, double yRangeMM, double rRangeDeg)
        {
            RandomRangeX = Math.Min(xRangeMM, 6.0);
            RandomRangeY = Math.Min(yRangeMM, 3.0);
            RandomRangeR = Math.Min(rRangeDeg, 45.0);
        }

        public void RandomizePartPosition()
        {
            // 用同一个 Random 实例，避免连续点击拿到同一组数
            PartOffsetX = (_rand.NextDouble() * 2.0 - 1.0) * RandomRangeX;
            PartOffsetY = (_rand.NextDouble() * 2.0 - 1.0) * RandomRangeY;
            PartRotationDeg = (_rand.NextDouble() * 2.0 - 1.0) * RandomRangeR;

            // 物料在平台上时，偏差直接体现在放料位上
            if (!_partHeld)
            {
                _partSX = PLACE_X + PartOffsetX;
                _partSY = PLACE_Y + PartOffsetY;
                _partSR = PartRotationDeg;
                _partSZ = PLACE_TOP;
            }
            Invalidate();
        }

        // ================= 取图 =================
        private Bitmap CaptureFrame()
        {
            Bitmap bmp = GetCameraImage(CaptureWidth, CaptureHeight);
            if (!IsDisposed && OnCameraFrameUpdated != null) OnCameraFrameUpdated(bmp);
            return bmp;
        }

        /// <summary>实时预览取图（小分辨率，保证不卡界面）。</summary>
        public void CapturePreview()
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => CapturePreview())); return; }
            Bitmap bmp = GetCameraImage(LiveCaptureWidth, LiveCaptureHeight);
            if (!IsDisposed && OnCameraFrameUpdated != null) OnCameraFrameUpdated(bmp);
        }

        public void TriggerCameraCapture()
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => TriggerCameraCapture())); return; }
            CaptureFrame();
        }

        public Bitmap CaptureAt(double x, double y, double z)
        {
            if (InvokeRequired) return (Bitmap)Invoke((Func<Bitmap>)(() => CaptureAt(x, y, z)));
            SetPosition(x, y, z);
            Bitmap frame = CaptureFrame();
            return OnCameraFrameUpdated != null ? (Bitmap)frame.Clone() : frame;
        }

        public Bitmap CaptureAt(double x, double y, double z, double r)
        {
            if (InvokeRequired) return (Bitmap)Invoke((Func<Bitmap>)(() => CaptureAt(x, y, z, r)));
            SetPosition(x, y, z, r);
            Bitmap frame = CaptureFrame();
            return OnCameraFrameUpdated != null ? (Bitmap)frame.Clone() : frame;
        }

        public Bitmap CaptureAt(double x, double y, double z, int imgWidth, int imgHeight)
        {
            if (InvokeRequired) return (Bitmap)Invoke((Func<Bitmap>)(() => CaptureAt(x, y, z, imgWidth, imgHeight)));
            int w = CaptureWidth, h = CaptureHeight;
            CaptureWidth = imgWidth; CaptureHeight = imgHeight;
            try { return CaptureAt(x, y, z); }
            finally { CaptureWidth = w; CaptureHeight = h; }
        }

        // ================= 投影 =================
        private double PartZMM() { return ZTIP0 / MM2U + (_curZ - _zMin); }

        private double PixelScaleAt(double Z)
        {
            double dz;
            if (_teleOn)
            {
                // 远心镜头：放大率恒定（不随高度变化），对位机下相机常用
                dz = _teleWD;
            }
            else
            {
                dz = Math.Abs(Z - _camZ);   // 下相机 Z>camZ，上相机 Z<camZ
                if (dz < 5.0) dz = 5.0;
            }
            return _fPx / dz;
        }

        private PointF ProjPoint(double X, double Y, double Z)
        {
            double s = PixelScaleAt(Z);
            double dxw = X - _camX, dyw = Y - _camY;
            double du = dxw * CamUx + dyw * CamUy;
            double dv = dxw * CamVx + dyw * CamVy;
            if (ImageFlipV) dv = -dv;

            // 转到像素坐标
            double u = du * s, v = dv * s;

            // 镜头径向畸变：距中心越远，位置偏移越大（真实镜头必有）
            if (_distK1 != 0 && _distHalfDiag > 1.0)
            {
                double hx = u / _distHalfDiag, hy = v / _distHalfDiag;
                double r2 = hx * hx + hy * hy;
                double k = 1.0 + _distK1 * r2;
                u *= k;
                v *= k;
            }

            return new PointF((float)(_pcx + u), (float)(_pcy + v));
        }

        private PointF LocalP(double lx, double ly, double Z)
        {
            double rad = _partAng * Math.PI / 180.0;
            double c = Math.Cos(rad), s = Math.Sin(rad);
            return ProjPoint(_partCx + lx * c - ly * s, _partCy + lx * s + ly * c, Z);
        }

        private bool PartInView(double X, double Y, double Z, double rMM)
        {
            var p = ProjPoint(X, Y, Z);
            double r = rMM * PixelScaleAt(Z);
            return p.X + r > 0 && p.X - r < _imgW && p.Y + r > 0 && p.Y - r < _imgH;
        }

        private static RectangleF RectOf(PointF[] pts)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            foreach (var p in pts)
            {
                if (p.X < minX) minX = p.X; if (p.X > maxX) maxX = p.X;
                if (p.Y < minY) minY = p.Y; if (p.Y > maxY) maxY = p.Y;
            }
            return new RectangleF(minX, minY, Math.Max(1f, maxX - minX), Math.Max(1f, maxY - minY));
        }

        // ================= 相机安装姿态 =================
        public void SetCameraMountByAngles(double xDirDeg, double yDirDeg)
        {
            double ax = xDirDeg * Math.PI / 180.0, ay = yDirDeg * Math.PI / 180.0;
            CamUx = Math.Cos(ax); CamUy = Math.Sin(ax);
            CamVx = Math.Cos(ay); CamVy = Math.Sin(ay);
            Invalidate();
        }

        public void SetCameraRotationDeg(double deg, bool flipV)
        {
            double t = deg * Math.PI / 180.0, c = Math.Cos(t), s = Math.Sin(t);
            CamUx = c; CamUy = s;
            CamVx = flipV ? s : -s;
            CamVy = flipV ? -c : c;
            Invalidate();
        }

        public static void SolveCameraMount(double[] robotX, double[] robotY, double[] pixelX, double[] pixelY, out double xDirDeg, out double yDirDeg)
        {
            int n = Math.Min(Math.Min(robotX.Length, robotY.Length), Math.Min(pixelX.Length, pixelY.Length));
            double sxx = 0, sxy = 0, sx = 0, syy = 0, sy = 0;
            double sxpx = 0, sypx = 0, spx = 0, sxpy = 0, sypy = 0, spy = 0;

            for (int i = 0; i < n; i++)
            {
                double x = robotX[i], y = robotY[i];
                sxx += x * x; sxy += x * y; sx += x;
                syy += y * y; sy += y;
                sxpx += x * pixelX[i]; sypx += y * pixelX[i]; spx += pixelX[i];
                sxpy += x * pixelY[i]; sypy += y * pixelY[i]; spy += pixelY[i];
            }

            double a0, a1, a2, b0, b1, b2;
            Solve3(sxx, sxy, sx, sxy, syy, sy, sx, sy, n, sxpx, sypx, spx, out a0, out a1, out a2);
            Solve3(sxx, sxy, sx, sxy, syy, sy, sx, sy, n, sxpy, sypy, spy, out b0, out b1, out b2);

            xDirDeg = Math.Atan2(b0, a0) * 180.0 / Math.PI;
            yDirDeg = Math.Atan2(b1, a1) * 180.0 / Math.PI;
        }

        private static void Solve3(double m00, double m01, double m02, double m10, double m11, double m12, double m20, double m21, double m22, double r0, double r1, double r2, out double x0, out double x1, out double x2)
        {
            double[,] a = { { m00, m01, m02, r0 }, { m10, m11, m12, r1 }, { m20, m21, m22, r2 } };
            for (int k = 0; k < 3; k++)
            {
                double piv = a[k, k];
                if (Math.Abs(piv) < 1e-12) { x0 = x1 = x2 = 0; return; }
                for (int j = k; j < 4; j++) a[k, j] /= piv;
                for (int i = 0; i < 3; i++)
                {
                    if (i == k) continue;
                    double f = a[i, k];
                    for (int j = k; j < 4; j++) a[i, j] -= f * a[k, j];
                }
            }
            x0 = a[0, 3]; x1 = a[1, 3]; x2 = a[2, 3];
        }

        // ================= 取图入口 =================
        public Bitmap GetCameraImage(int imgWidth, int imgHeight)
        {
            _imgW = imgWidth; _imgH = imgHeight;

            _camX = WCX;
            _camY = WCY;
            _camZ = CAM_Z_MM;
            _fPx = imgWidth * FOCAL_MM / SENSOR_W_MM;
            _pcx = imgWidth * 0.5;
            _pcy = imgHeight * 0.5;

            _teleOn = LowerTelecentric;
            _teleWD = ZTipMM(_zMin) - CAM_Z_MM;   // 标称工作距离（Z=0 时工件到镜头）

            // 当前相机的畸变参数（半对角用于归一化）
            _distK1 = LowerDistortionK1;
            _distHalfDiag = 0.5 * Math.Sqrt((double)imgWidth * imgWidth + (double)imgHeight * imgHeight);

            UpdatePartPose();

            double partZ = _partZmm;
            IsPartInView = PartInView(_partCx, _partCy, partZ, PART_W * 0.55);

            var bmp = new Bitmap(imgWidth, imgHeight, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var bg = new LinearGradientBrush(new Rectangle(0, 0, imgWidth, imgHeight),
                            Color.FromArgb(46, 50, 57), Color.FromArgb(16, 18, 22), 90f))
                    g.FillRectangle(bg, 0, 0, imgWidth, imgHeight);

                DrawSceneFromBelow(g);      // 仰视：横梁 / 立柱 / 电机 / 吸嘴盘 / 吸嘴
                DrawRingLightGlow(g);

                // 下相机看到的是被吸住的东西；标定片掉到镜头上时也能看到
                bool calOnLens = _calPlaced && !_calHeld
                              && Math.Abs(_calX - WCX) < 70 && Math.Abs(_calY - WCY) < 70
                              && _calZ < CAM_LENS_TOP / MM2U + 6;

                if (_calHeld || calOnLens) DrawCalPlateImage(g, _calX, _calY, _calR, _calZ + CAL_H);
                else DrawPartInImage(g, partZ);

                // 光路顺序：物体 → 镜头（离焦弥散）→ 暗角 → 传感器 → 噪声
                ApplyDefocusBlur(g, bmp, partZ);

                DrawLensShading(g);
            }

            AddSensorNoise(bmp, 9);
            return bmp;
        }

        // ================= 上相机（俯视放料台） =================
        /// <summary>上相机取图：俯视产品2与标定片。</summary>
        public Bitmap GetUpperCameraImage(int imgWidth, int imgHeight)
        {
            _imgW = imgWidth; _imgH = imgHeight;

            double su = CamUx, su2 = CamUy, sv = CamVx, sv2 = CamVy;
            bool fv = ImageFlipV;

            _camX = UCAM_X; _camY = UCAM_Y; _camZ = UCAM_LENS_Z;
            _fPx = imgWidth * UCAM_FOCAL / UCAM_SENSOR;
            _pcx = imgWidth * 0.5;
            _pcy = imgHeight * 0.5;
            _teleOn = false;   // 上相机用普通 FA 镜头（大视野）

            _distK1 = UpperDistortionK1;
            _distHalfDiag = 0.5 * Math.Sqrt((double)imgWidth * imgWidth + (double)imgHeight * imgHeight);
            // 上相机从正上方俯视，与下相机（从下往上看）是镜像关系：
            // 同一工件在两边图像里方向相反，这里取竖直镜像。
            CamUx = 1; CamUy = 0; CamVx = 0; CamVy = 1; ImageFlipV = UpperImageFlipV;

            UpdatePartPose();

            var bmp = new Bitmap(imgWidth, imgHeight, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var bg = new LinearGradientBrush(new Rectangle(0, 0, imgWidth, imgHeight),
                            Color.FromArgb(34, 38, 44), Color.FromArgb(16, 18, 22), 90f))
                    g.FillRectangle(bg, 0, 0, imgWidth, imgHeight);

                DrawStageInImage(g);

                // 光路顺序：物体 → 镜头（离焦弥散）→ 暗角 → 传感器 → 噪声
                ApplyDefocusBlur(g, bmp, STAGE_TOP + PROD_H + CAL_H);

                DrawLensShading(g);
            }

            CamUx = su; CamUy = su2; CamVx = sv; CamVy = sv2; ImageFlipV = fv;
            AddSensorNoise(bmp, 9);
            return bmp;
        }

        public void TriggerUpperCameraCapture()
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => TriggerUpperCameraCapture())); return; }
            if (IsDisposed) return;

            Bitmap bmp = GetUpperCameraImage(UpperCaptureWidth, UpperCaptureHeight);
            if (OnUpperCameraFrameUpdated != null) OnUpperCameraFrameUpdated(bmp);
        }

        private PointF ProjRot(double cx, double cy, double lx, double ly, double angDeg, double z)
        {
            double rad = angDeg * Math.PI / 180.0, c = Math.Cos(rad), s = Math.Sin(rad);
            return ProjPoint(cx + lx * c - ly * s, cy + lx * s + ly * c, z);
        }

        private void DrawStageInImage(Graphics g)
        {
            double zStage = STAGE_TOP, zProd = STAGE_TOP + PROD_H, zCal = zProd + CAL_H;

            var q = new[] {
                ProjPoint(STAGE_X - STAGE_W/2, STAGE_Y - STAGE_D/2, zStage),
                ProjPoint(STAGE_X + STAGE_W/2, STAGE_Y - STAGE_D/2, zStage),
                ProjPoint(STAGE_X + STAGE_W/2, STAGE_Y + STAGE_D/2, zStage),
                ProjPoint(STAGE_X - STAGE_W/2, STAGE_Y + STAGE_D/2, zStage) };
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(q);
                using (var br = new SolidBrush(Color.FromArgb(78, 84, 92))) g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(150, 40, 44, 50), 2f)) g.DrawPath(pen, path);
            }

            double pcx = STAGE_X + _prodOffX, pcy = STAGE_Y + _prodOffY;
            var pq = new[] {
                ProjRot(pcx, pcy, -PROD_W/2, -PROD_D/2, _prodOffR, zProd),
                ProjRot(pcx, pcy,  PROD_W/2, -PROD_D/2, _prodOffR, zProd),
                ProjRot(pcx, pcy,  PROD_W/2,  PROD_D/2, _prodOffR, zProd),
                ProjRot(pcx, pcy, -PROD_W/2,  PROD_D/2, _prodOffR, zProd) };
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(pq);
                using (var br = new SolidBrush(Color.FromArgb(46, 92, 62))) g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(190, 30, 60, 40), 2f)) g.DrawPath(pen, path);
            }

            double mfx = PROD_W * 0.36, mfy = PROD_D * 0.33;
            DrawFiducial(g, ProjRot(pcx, pcy, -mfx, -mfy, _prodOffR, zProd), 5.0);
            DrawFiducial(g, ProjRot(pcx, pcy, mfx, -mfy, _prodOffR, zProd), 5.0);
            DrawFiducial(g, ProjRot(pcx, pcy, -mfx, mfy, _prodOffR, zProd), 5.0);

            var bq = new[] {
                ProjRot(pcx, pcy, -PART_W/2, -PART_D/2, _prodOffR, zProd),
                ProjRot(pcx, pcy,  PART_W/2, -PART_D/2, _prodOffR, zProd),
                ProjRot(pcx, pcy,  PART_W/2,  PART_D/2, _prodOffR, zProd),
                ProjRot(pcx, pcy, -PART_W/2,  PART_D/2, _prodOffR, zProd) };

            // 纯白色，实线（默认），线宽加粗为 3.5f
            using (var pen = new Pen(Color.White, 3.5f))
            {
                g.DrawPolygon(pen, bq);
            }

            // 标定片：按它当前的真实位姿画（位置/角度改了就跟着动，上相机同样）
            if (_calPlaced) DrawCalPlateImage(g, _calX, _calY, _calR, zCal);

            // 吸嘴上的工件（移到放料台上方时，上相机同样能拍到）
            if (Math.Abs(_partCx - UCAM_X) < 130 && Math.Abs(_partCy - UCAM_Y) < 130)
            {
                double pz = _partZmm;
                var wq = new[] {
                    ProjRot(_partCx, _partCy, -PART_W/2, -PART_D/2, _partAng, pz),
                    ProjRot(_partCx, _partCy,  PART_W/2, -PART_D/2, _partAng, pz),
                    ProjRot(_partCx, _partCy,  PART_W/2,  PART_D/2, _partAng, pz),
                    ProjRot(_partCx, _partCy, -PART_W/2,  PART_D/2, _partAng, pz) };
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(wq);
                    using (var br = new LinearGradientBrush(RectOf(wq),
                                Color.FromArgb(240, 208, 104), Color.FromArgb(158, 116, 26), 55f))
                        g.FillPath(br, path);
                    using (var pen = new Pen(Color.FromArgb(150, 92, 62, 8), 1.4f))
                        g.DrawPath(pen, path);
                }

                DrawPartDisc(g, _partCx, _partCy, 20, 0, _partAng, pz, 6.0,
                    Color.FromArgb(24, 24, 26), Color.FromArgb(180, 210, 214, 220));
                DrawPartDisc(g, _partCx, _partCy, -20, -10, _partAng, pz, 2.0,
                    Color.FromArgb(24, 24, 26), Color.FromArgb(160, 210, 214, 220));
                DrawPartDisc(g, _partCx, _partCy, -20, 10, _partAng, pz, 2.0,
                    Color.FromArgb(24, 24, 26), Color.FromArgb(160, 210, 214, 220));

                var mq = new[] {
                    ProjRot(_partCx, _partCy, -PART_W/2 + 4, -PART_D/2 + 4, _partAng, pz),
                    ProjRot(_partCx, _partCy, -PART_W/2 + 16, -PART_D/2 + 4, _partAng, pz),
                    ProjRot(_partCx, _partCy, -PART_W/2 + 16, -PART_D/2 + 10, _partAng, pz),
                    ProjRot(_partCx, _partCy, -PART_W/2 + 4, -PART_D/2 + 10, _partAng, pz) };
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(mq);
                    using (var br = new SolidBrush(Color.FromArgb(85, 128, 226))) g.FillPath(br, path);
                }

                // 四轴吸嘴机构：从上面看会挡住工件（真实遮挡，不能透视）
                DrawHeadInUpper(g);
            }

            var c0 = ProjPoint(STAGE_X, STAGE_Y, zProd);
            using (var pen = new Pen(Color.FromArgb(120, 120, 210, 250), 1f))
            {
                g.DrawLine(pen, c0.X - 14, c0.Y, c0.X + 14, c0.Y);
                g.DrawLine(pen, c0.X, c0.Y - 14, c0.X, c0.Y + 14);
            }

        }

        /// <summary>上相机里的四轴吸嘴机构（在工件上方，会真实遮挡工件）。</summary>
        private void DrawHeadInUpper(Graphics g)
        {
            if (Math.Abs(_curX - UCAM_X) > 140 || Math.Abs(_curY - UCAM_Y) > 140) return;

            double tip = ZTipMM(_curZ);
            double plateZ = tip + NOZ_LEN;
            double motorZ = plateZ + PLATE_T;
            double colZ = motorZ + MOTOR_H;

            // 三个吸嘴
            double rad = _curR * Math.PI / 180.0;
            var cc = ProjPoint(_curX, _curY, tip);
            double sTip = PixelScaleAt(tip);
            double rNoz = 3.6 * sTip;
            double rRing = R_NOZ_MM * MM2U * sTip;
            for (int k = 0; k < 3; k++)
            {
                double a = rad + k * Math.PI * 2.0 / 3.0;
                float nx = (float)(cc.X + Math.Cos(a) * rRing);
                float ny = (float)(cc.Y + Math.Sin(a) * rRing);
                using (var br = new SolidBrush(Color.FromArgb(235, 206, 212, 220)))
                    g.FillEllipse(br, nx - (float)rNoz, ny - (float)rNoz, (float)(rNoz * 2), (float)(rNoz * 2));
                using (var pen = new Pen(Color.FromArgb(220, 140, 148, 158), 1.2f))
                    g.DrawEllipse(pen, nx - (float)rNoz, ny - (float)rNoz, (float)(rNoz * 2), (float)(rNoz * 2));
            }

            // 吸嘴盘
            var p0 = ProjPoint(_curX, _curY, plateZ);
            double rPlate = PLATE_R * PixelScaleAt(plateZ);
            using (var br = new SolidBrush(Color.FromArgb(248, 178, 188, 200)))
                g.FillEllipse(br, (float)(p0.X - rPlate), (float)(p0.Y - rPlate), (float)(rPlate * 2), (float)(rPlate * 2));
            using (var pen = new Pen(Color.FromArgb(235, 120, 128, 138), 1.6f))
                g.DrawEllipse(pen, (float)(p0.X - rPlate), (float)(p0.Y - rPlate), (float)(rPlate * 2), (float)(rPlate * 2));

            // R 电机
            var m0 = ProjPoint(_curX, _curY, motorZ);
            double rMotor = MOTOR_R * PixelScaleAt(motorZ);
            using (var br = new SolidBrush(Color.FromArgb(248, 22, 24, 28)))
                g.FillEllipse(br, (float)(m0.X - rMotor), (float)(m0.Y - rMotor), (float)(rMotor * 2), (float)(rMotor * 2));
            using (var pen = new Pen(Color.FromArgb(235, 70, 76, 86), 1.6f))
                g.DrawEllipse(pen, (float)(m0.X - rMotor), (float)(m0.Y - rMotor), (float)(rMotor * 2), (float)(rMotor * 2));

            // Z 立柱
            var c0 = ProjPoint(_curX, _curY, colZ);
            float half = (float)(13.0 * PixelScaleAt(colZ));
            using (var br = new SolidBrush(Color.FromArgb(248, 52, 58, 66)))
                g.FillRectangle(br, c0.X - half, c0.Y - half, half * 2, half * 2);
            using (var pen = new Pen(Color.FromArgb(235, 92, 100, 110), 1.6f))
                g.DrawRectangle(pen, c0.X - half, c0.Y - half, half * 2, half * 2);
        }

        private void DrawPartDisc(Graphics g, double cx, double cy, double lx, double ly, double angDeg, double z, double rMM, Color fill, Color edge)
        {
            var p = ProjRot(cx, cy, lx, ly, angDeg, z);
            double s = PixelScaleAt(z);
            float r = (float)(rMM * s);
            if (r < 0.5f) return;
            using (var br = new SolidBrush(fill)) g.FillEllipse(br, p.X - r, p.Y - r, r * 2, r * 2);
            using (var pen = new Pen(edge, Math.Max(1f, r * 0.12f))) g.DrawEllipse(pen, p.X - r, p.Y - r, r * 2, r * 2);
        }

        private void DrawFiducial(Graphics g, PointF p, double rMM)
        {
            float r = (float)(rMM * (_fPx / (UCAM_LENS_Z - (STAGE_TOP + PROD_H))));
            if (r < 2f) r = 2f;

            using (var br = new SolidBrush(Color.FromArgb(225, 240, 240, 235)))
                g.FillEllipse(br, p.X - r, p.Y - r, r * 2, r * 2);
            using (var pen = new Pen(Color.FromArgb(220, 25, 25, 25), Math.Max(1.5f, r * 0.35f)))
                g.DrawEllipse(pen, p.X - r, p.Y - r, r * 2, r * 2);
        }

        /// <summary>标定片：黑白棋盘格 + 二维码标识。</summary>
        private void DrawCalPlateImage(Graphics g, double cx, double cy, double ang, double z)
        {
            var pq = new[] {
                ProjRot(cx, cy, -CAL_W/2, -CAL_D/2, ang, z),
                ProjRot(cx, cy,  CAL_W/2, -CAL_D/2, ang, z),
                ProjRot(cx, cy,  CAL_W/2,  CAL_D/2, ang, z),
                ProjRot(cx, cy, -CAL_W/2,  CAL_D/2, ang, z) };
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(pq);
                using (var br = new SolidBrush(Color.FromArgb(245, 245, 245))) g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(200, 30, 30, 30), 1.5f)) g.DrawPath(pen, path);
            }

            double cw = CAL_W / CAL_NX, ch = CAL_D / CAL_NY;
            for (int i = 0; i < CAL_NX; i++)
            {
                for (int j = 0; j < CAL_NY; j++)
                {
                    if (((i + j) & 1) == 0) continue;
                    double x0 = -CAL_W / 2 + i * cw, y0 = -CAL_D / 2 + j * ch;
                    var cell = new[] {
                        ProjRot(cx, cy, x0,      y0,      ang, z),
                        ProjRot(cx, cy, x0 + cw, y0,      ang, z),
                        ProjRot(cx, cy, x0 + cw, y0 + ch, ang, z),
                        ProjRot(cx, cy, x0,      y0 + ch, ang, z) };
                    using (var path = new GraphicsPath())
                    {
                        path.AddPolygon(cell);
                        using (var br = new SolidBrush(Color.FromArgb(236, 20, 20, 20))) g.FillPath(br, path);
                    }
                }
            }

            double qx = -CAL_W / 2 + 8, qy = -CAL_D / 2 + 8, qs = 22;
            using (var brw = new SolidBrush(Color.FromArgb(240, 250, 250, 250)))
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(new[] {
                    ProjRot(cx, cy, qx, qy, ang, z), ProjRot(cx, cy, qx+qs, qy, ang, z),
                    ProjRot(cx, cy, qx+qs, qy+qs, ang, z), ProjRot(cx, cy, qx, qy+qs, ang, z) });
                g.FillPath(brw, path);
            }

            using (var br = new SolidBrush(Color.FromArgb(240, 20, 20, 20)))
            {
                DrawQrBox(g, cx, cy, qx, qy, ang, z, br);
                DrawQrBox(g, cx, cy, qx + qs - 7, qy, ang, z, br);
                DrawQrBox(g, cx, cy, qx, qy + qs - 7, ang, z, br);

                var rnd = new Random(20241209);
                for (int i = 0; i < 26; i++)
                {
                    double dx = qx + 2 + rnd.Next(0, 15);
                    double dy = qy + 2 + rnd.Next(0, 15);
                    if (dx < qx + 8 && dy < qy + 8) continue;
                    if (dx > qx + qs - 8 && dy < qy + 8) continue;
                    if (dx < qx + 8 && dy > qy + qs - 8) continue;
                    using (var path = new GraphicsPath())
                    {
                        path.AddPolygon(new[] {
                            ProjRot(cx, cy, dx, dy, ang, z), ProjRot(cx, cy, dx+2, dy, ang, z),
                            ProjRot(cx, cy, dx+2, dy+2, ang, z), ProjRot(cx, cy, dx, dy+2, ang, z) });
                        g.FillPath(br, path);
                    }
                }
            }
        }

        private void DrawQrBox(Graphics g, double cx, double cy, double x, double y, double ang, double z, Brush br)
        {
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(new[] {
                    ProjRot(cx, cy, x, y, ang, z), ProjRot(cx, cy, x+7, y, ang, z),
                    ProjRot(cx, cy, x+7, y+7, ang, z), ProjRot(cx, cy, x, y+7, ang, z) });
                g.FillPath(br, path);
            }
            using (var br2 = new SolidBrush(Color.FromArgb(240, 250, 250, 250)))
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(new[] {
                    ProjRot(cx, cy, x+2, y+2, ang, z), ProjRot(cx, cy, x+5, y+2, ang, z),
                    ProjRot(cx, cy, x+5, y+5, ang, z), ProjRot(cx, cy, x+2, y+5, ang, z) });
                g.FillPath(br2, path);
            }
        }

        private void UpdatePartPose()
        {
            if (_partHeld)
            {
                _partCx = _curX + _relX;
                _partCy = _curY + _relY;
                _partAng = _curR + _relR;
                _partZmm = ZTipMM(_curZ);
            }
            else
            {
                _partCx = _partSX;
                _partCy = _partSY;
                _partAng = _partSR;
                _partZmm = _partSZ + PART_H;
            }

            // 标定片
            if (_calHeld)
            {
                _calX = _curX + _calRelX;
                _calY = _curY + _calRelY;
                _calR = _curR + _calRelR;
                _calZ = ZTipMM(_curZ) - CAL_H;
            }
            // 未吸住时保持"放下时的真实位姿"，不再强制回到台上
        }

        private double ZTipMM(double z) { return ZTIP0 / MM2U + (z - _zMin); }

        /// <summary>吸嘴是否已触到平台上的物料（XY 在物料范围内，且已下降到物料顶面）。</summary>
        public bool IsTouchingPart()
        {
            if (_partHeld) return false;

            double dx = _curX - _partSX, dy = _curY - _partSY;
            double rad = (_partSR - _curR) * Math.PI / 180.0;
            double c = Math.Cos(rad), s = Math.Sin(rad);
            double lx = dx * c + dy * s;
            double ly = -dx * s + dy * c;

            if (Math.Abs(lx) > PART_W * 0.5 || Math.Abs(ly) > PART_D * 0.5) return false;

            return ZTipMM(_curZ) <= _partSZ + PART_H + 2.0;
        }

        /// <summary>打开吸气：只有触到物料时才吸得住。</summary>
        public void VacuumOnAction()
        {
            VacuumOn = true;
            CheckPick();
            UpdateButtonStates();
            Invalidate();
        }

        /// <summary>关闭吸气：已吸住的物料被放下。</summary>
        public void VacuumOffAction()
        {
            VacuumOn = false;
            ReleasePart();
            UpdateButtonStates();
            Invalidate();
        }

        private void CheckPick()
        {
            if (!VacuumOn) return;
            if (_partHeld || _calHeld) return;

            // 标定片优先
            if (_calPlaced && IsTouchingCal())
            {
                if (CalPlateSnapOnPick)
                {
                    // 可选：吸起后自动对中（偏移只影响台上位置，拍照永远在正中）
                    _calRelX = 0;
                    _calRelY = 0;
                    _calRelR = 0;
                }
                else
                {
                    // 真实物理（默认）：在哪儿吸住就保持那个相对偏移，
                    // 标定片歪着被吸走 → 下相机拍到的位置/角度也跟着歪
                    _calRelX = _calX - _curX;
                    _calRelY = _calY - _curY;
                    _calRelR = _calR - _curR;
                }
                _calHeld = true;
                _calPlaced = false;
                Invalidate();
                return;
            }

            if (!IsTouchingPart()) return;

            _relX = _partSX - _curX;
            _relY = _partSY - _curY;
            _relR = _partSR - _curR;
            _partHeld = true;
            Invalidate();
        }

        /// <summary>吸嘴是否触到标定片（按标定片当前真实位姿判断）。</summary>
        public bool IsTouchingCal()
        {
            if (_calHeld || !_calPlaced) return false;

            double dx = _curX - _calX, dy = _curY - _calY;
            if (Math.Abs(dx) > CAL_W * 0.5 || Math.Abs(dy) > CAL_D * 0.5) return false;

            return ZTipMM(_curZ) <= _calZ + CAL_H + 5.0;
        }

        /// <summary>当前是否可以吸起标定片（布尔形式，流程里可直接 if 判断）。</summary>
        public bool CanPickCal { get { return _calPlaced && !_calHeld && IsTouchingCal(); } }

        /// <summary>标定片吸取诊断（吸不起来时看这里）。</summary>
        public string CalPickInfo
        {
            get
            {
                if (_calHeld) return "已吸住标定片";
                if (!_calPlaced) return "标定片未放置：先调 PlaceCalPlate()";
                double dx = _curX - _calX, dy = _curY - _calY;
                if (Math.Abs(dx) > CAL_W * 0.5 || Math.Abs(dy) > CAL_D * 0.5)
                    return string.Format("XY 不在标定片上方：偏差 {0:F1},{1:F1}（限 ±{2:F0}）", dx, dy, CAL_W * 0.5);
                double dz = ZTipMM(_curZ) - (_calZ + CAL_H);
                if (dz > 5.0) return string.Format("Z 太高：吸嘴尖端高出标定片 {0:F2}mm（限 5mm，把放料点位 Z 往下降）", dz);
                return "可以吸取（位置/高度都到位）";
            }
        }

        // ================= 产品2 / 标定片 =================
        /// <summary>产品2 随机偏差（模拟贴装前的来料偏差）。</summary>
        public void RandomizeProduct()
        {
            _prodOffX = (_rand.NextDouble() * 2.0 - 1.0) * 4.0;
            _prodOffY = (_rand.NextDouble() * 2.0 - 1.0) * 4.0;
            _prodOffR = (_rand.NextDouble() * 2.0 - 1.0) * 2.0;
            Invalidate();
        }

        /// <summary>产品2 偏差归零。</summary>
        public void ResetProduct()
        {
            _prodOffX = 0; _prodOffY = 0; _prodOffR = 0;
            Invalidate();
        }

        // ===== 标定片放置位置（调试用：随时可调，上/下相机同步生效）=====
        /// <summary>标定片相对放料台中心的 X 偏移（mm）。允许 ±55（再大就悬出台面）。</summary>
        public double CalPlaceOffsetX = 0;
        /// <summary>标定片相对放料台中心的 Y 偏移（mm）。允许 ±55。</summary>
        public double CalPlaceOffsetY = 0;
        /// <summary>标定片放置角度（deg，绕自身中心）。</summary>
        public double CalPlaceOffsetR = 0;

        /// <summary>
        /// 标定片被吸起时是否自动对中（默认 false = 真实物理）。
        /// false = 在哪儿吸住就带着那个相对偏移去拍照：台上摆歪了，下相机里也是歪的；
        /// true  = 吸起后回到吸嘴轴线，偏移只影响"摆在台面上的位置"，拍照永远在正中。
        /// </summary>
        public bool CalPlateSnapOnPick = false;

        /// <summary>标定片放到产品2标准贴合位（放料台中心 + 可调偏移）。</summary>
        public void PlaceCalPlate()
        {
            _calHeld = false;
            _calPlaced = true;
            // 真实位置 = 放料台中心 + 偏移；以后所有成像/3D/吸取判断都用这个实际位置
            _calX = STAGE_X + CalPlaceOffsetX;
            _calY = STAGE_Y + CalPlaceOffsetY;
            _calR = CalPlaceOffsetR;
            _calZ = STAGE_TOP + PROD_H;
            Invalidate();
        }

        /// <summary>移除台上的标定片。</summary>
        public void RemoveCalPlate()
        {
            _calHeld = false;
            _calPlaced = false;
            Invalidate();
        }

        /// <summary>标定片开关：第一次点显示在放料台标准位，再点一次消失。</summary>
        public void ToggleCalPlate()
        {
            if (_calPlaced || _calHeld) RemoveCalPlate();
            else PlaceCalPlate();
        }

        /// <summary>吸嘴压在物料上时横向移动，会把物料顶走（模拟碰歪）。</summary>
        private void CheckPush()
        {
            double dx = _curX - _lastHeadX;
            double dy = _curY - _lastHeadY;
            _lastHeadX = _curX;
            _lastHeadY = _curY;

            if (!EnableCollisionPush) return;
            if (_partHeld) return;
            if (Math.Abs(dx) < 1e-9 && Math.Abs(dy) < 1e-9) return;
            if (Math.Abs(dx) > 20 || Math.Abs(dy) > 20) return;   // 视为瞬移，不拖动

            // 吸嘴是否压在物料上（XY 有重叠 且 吸嘴尖端已到物料顶面以下）
            double ddx = _curX - _partSX, ddy = _curY - _partSY;
            double rad = (_partSR - _curR) * Math.PI / 180.0;
            double c = Math.Cos(rad), s = Math.Sin(rad);
            double lx = ddx * c + ddy * s;
            double ly = -ddx * s + ddy * c;
            bool overPart = Math.Abs(lx) <= PART_W * 0.5 && Math.Abs(ly) <= PART_D * 0.5;
            bool pressing = ZTipMM(_curZ) <= _partSZ + PART_H + 0.2;

            if (!overPart || !pressing)
            {
                _wasPressing = false;
                return;
            }

            // 刚接触的这一帧不推（避免"落下来那一步"把物料顶走）
            if (!_wasPressing)
            {
                _wasPressing = true;
                return;
            }

            _partSX += dx;
            _partSY += dy;
            PartOffsetX = _partSX - PLACE_X;
            PartOffsetY = _partSY - PLACE_Y;
            Invalidate();
        }

        private void ReleasePart()
        {
            if (_calHeld)
            {
                _calX = _curX + _calRelX;
                _calY = _curY + _calRelY;
                _calR = _curR + _calRelR;
                _calHeld = false;

                bool overStage = Math.Abs(_calX - STAGE_X) <= STAGE_W * 0.5 + CAL_W * 0.5
                              && Math.Abs(_calY - STAGE_Y) <= STAGE_D * 0.5 + CAL_D * 0.5;
                bool overCam = Math.Abs(_calX - WCX) <= 42 && Math.Abs(_calY - WCY) <= 42;

                if (overStage) _calZ = STAGE_TOP + PROD_H;          // 落回放料台
                else if (overCam) _calZ = CAM_LENS_TOP / MM2U;      // 掉到下相机上（镜头/环光顶面）
                else _calZ = 0;                                     // 掉到机台底座

                _calPlaced = true;
                Invalidate();
                return;
            }

            if (!_partHeld) return;

            _partSX = _curX + _relX;
            _partSY = _curY + _relY;
            _partSR = _curR + _relR;
            _partHeld = false;

            // 判断落在哪个台
            bool onStage = Math.Abs(_partSX - STAGE_X) <= STAGE_W * 0.5 + PART_W * 0.5
                        && Math.Abs(_partSY - STAGE_Y) <= STAGE_D * 0.5 + PART_D * 0.5;
            bool overPlatform = Math.Abs(_partSX - PLACE_X) <= PLACE_W * 0.5 + PART_W * 0.5
                             && Math.Abs(_partSY - PLACE_Y) <= PLACE_D * 0.5 + PART_D * 0.5;

            if (onStage)
            {
                // 落在放料台：叠加放料台偏差
                _partSX += PlaceOffsetX;
                _partSY += PlaceOffsetY;
                _partSR += PlaceOffsetR;
                _partSZ = STAGE_TOP + PROD_H + PlaceOffsetZ;   // 产品2 顶面
            }
            else
            {
                _partSZ = overPlatform ? PLACE_TOP : 0;
            }

            // 记录相对标准位的偏差（便于观察纠偏结果）
            PartOffsetX = _partSX - PLACE_X;
            PartOffsetY = _partSY - PLACE_Y;
            PartRotationDeg = _partSR;

            Invalidate();
        }

        /// <summary>工件位置重置：回到标准放料位（偏差归零）。</summary>
        public void ResetPartToStandard()
        {
            VacuumOn = false;
            _partHeld = false;
            PartOffsetX = 0; PartOffsetY = 0; PartRotationDeg = 0;
            _partSX = PLACE_X; _partSY = PLACE_Y; _partSR = 0; _partSZ = PLACE_TOP;
            UpdateButtonStates();
            Invalidate();
        }

        // ================= 放料台偏差（只新增，不影响原有逻辑） =================
        // 原有 PartOffsetX/Y/R = 黄色工件相对【取料平台】标准位的偏差
        // 下面这组     = 黄色工件相对【放料平台】标准放料位的偏差（放料到台上时才叠加）

        /// <summary>放料台上落料的 X 偏差（mm）。</summary>
        public double PlaceOffsetX = 0;
        /// <summary>放料台上落料的 Y 偏差（mm）。</summary>
        public double PlaceOffsetY = 0;
        /// <summary>放料台上落料的角度偏差（deg）。</summary>
        public double PlaceOffsetR = 0;
        /// <summary>放料台上落料的高度偏差（mm，正=抬高）。</summary>
        public double PlaceOffsetZ = 0;

        /// <summary>放料台标准放料位 X（= STAGE_X）。</summary>
        public double StdStageX { get { return STAGE_X; } }
        /// <summary>放料台标准放料位 Y（= STAGE_Y）。</summary>
        public double StdStageY { get { return STAGE_Y; } }


        private void UpdateButtonStates()
        {
            if (_btnVacOn == null || _btnVacOff == null || _btnPartReset == null) return;

            bool touching = IsTouchingPart() || IsTouchingCal();
            bool canOn = !_partHeld && !_calHeld && touching;

            _btnVacOn.Enabled = VacuumOn || canOn;
            _btnVacOn.BackColor = VacuumOn
                ? Color.FromArgb(46, 139, 87)
                : (canOn ? Color.FromArgb(58, 96, 78) : Color.FromArgb(58, 58, 58));

            _btnVacOff.Enabled = VacuumOn || _partHeld;
            _btnVacOff.BackColor = (VacuumOn || _partHeld)
                ? Color.FromArgb(140, 70, 70)
                : Color.FromArgb(58, 58, 58);
        }

        // ---------- 仰视机构 ----------
        private struct CvFace
        {
            public PointF[] Poly;
            public Color Fill;
            public Color Edge;
            public double Depth;
        }

        private void DrawSceneFromBelow(Graphics g)
        {
            var list = new List<CvFace>();

            double mx = MapX(_curX), my = MapY(_curY);
            double zt = ZTip(_curZ);
            double plateZ0 = zt + NOZ_LEN;
            double motorZ0 = plateZ0 + PLATE_T;
            double motorTop = motorZ0 + MOTOR_H;

            // 横梁（中间那条长轴）+ 顶部盖条
            CvBox(list, 2, my - 8, BEAM_Z, MW - 4, my + 8, BEAM_Z + 16, C_Rail);
            CvBox(list, 2, my - 8, BEAM_Z + 16, MW - 4, my + 8, BEAM_Z + 18, C_HeadTop);

            // 两侧 Y 滑块
            CvBox(list, 12 - 8, my - 8, RAIL_TOP + 6, 12 + 8, my + 8, RAIL_TOP + 18, C_Head);
            CvBox(list, MW - 12 - 8, my - 8, RAIL_TOP + 6, MW - 12 + 8, my + 8, RAIL_TOP + 18, C_Head);

            // 两侧导轨
            CvBox(list, 12 - 3, 4, RAIL_TOP, 12 + 3, MD - 4, RAIL_TOP + 6, C_Rail);
            CvBox(list, MW - 12 - 3, 4, RAIL_TOP, MW - 12 + 3, MD - 4, RAIL_TOP + 6, C_Rail);

            // Z 立柱
            if (BEAM_Z > motorTop)
                CvBox(list, mx - 13, my - 13, motorTop, mx + 13, my + 13, BEAM_Z, C_Column);

            // Z 滑块
            CvBox(list, mx - 18, my - 16, BEAM_Z - 18, mx + 18, my + 16, BEAM_Z, C_Head);

            // R 电机
            CvPrism(list, mx, my, motorZ0, motorTop, MOTOR_R * 2 * MM2U, C_Motor, 16);

            // 吸嘴盘
            CvPrism(list, mx, my, plateZ0, motorZ0, PLATE_R * 2 * MM2U, C_Rail, 20);

            // 三个吸嘴
            double rad = _curR * Math.PI / 180.0;
            for (int k = 0; k < 3; k++)
            {
                double a = rad + k * Math.PI * 2.0 / 3.0;
                double nx = mx + R_NOZ_MM * MM2U * Math.Cos(a);
                double ny = my + R_NOZ_MM * MM2U * Math.Sin(a);
                CvPrism(list, nx, ny, zt, plateZ0, 7.2, C_Nozzle, 10);
            }

            list.Sort(delegate (CvFace a, CvFace b) { return b.Depth.CompareTo(a.Depth); });

            foreach (var f in list)
            {
                if (f.Poly == null || f.Poly.Length < 3) continue;
                float k = (float)(1.10 - (f.Depth - 60.0) / 1000.0);
                if (k > 1.05f) k = 1.05f;
                if (k < 0.55f) k = 0.55f;

                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(f.Poly);
                    using (var br = new SolidBrush(Shade(f.Fill, k)))
                        g.FillPath(br, path);
                    using (var pen = new Pen(Shade(f.Fill, k * 1.28f), 1.1f))
                        g.DrawPath(pen, path);
                }
            }
        }

        // 模型单位 -> 世界毫米
        private double WW_X(double u) { return (u - 16) / MM2U + _xMin; }
        private double WW_Y(double u) { return (u - 10) / MM2U + _yMin; }
        private double WW_Z(double u) { return u / MM2U; }

        private void CvBox(List<CvFace> list, double x0, double y0, double z0, double x1, double y1, double z1, Color c)
        {
            // 相机垂直安装：同一个零件按"一个深度"投影，避免上下端放大率不同产生梯形（假俯视）
            double zRef = WW_Z(Math.Min(z0, z1));
            var pts = new PointF[]
            {
                ProjPoint(WW_X(x0), WW_Y(y0), zRef),
                ProjPoint(WW_X(x1), WW_Y(y0), zRef),
                ProjPoint(WW_X(x1), WW_Y(y1), zRef),
                ProjPoint(WW_X(x0), WW_Y(y1), zRef)
            };

            list.Add(new CvFace { Poly = pts, Fill = c, Edge = Shade(c, 0.5f), Depth = zRef - _camZ });
        }

        private void CvPrism(List<CvFace> list, double cx, double cy, double z0, double z1, double dia, Color c, int seg)
        {
            if (seg < 6) seg = 6;
            double r = dia * 0.5;
            double zRef = WW_Z(Math.Min(z0, z1));
            var pts = new PointF[seg];
            for (int i = 0; i < seg; i++)
            {
                double a = i * Math.PI * 2 / seg;
                pts[i] = ProjPoint(WW_X(cx + r * Math.Cos(a)), WW_Y(cy + r * Math.Sin(a)), zRef);
            }
            list.Add(new CvFace { Poly = pts, Fill = c, Edge = Shade(c, 0.5f), Depth = zRef - _camZ });
        }

        private static PointF[] Hull(PointF[] src)
        {
            int n = src.Length;
            if (n < 3) return src;

            var arr = (PointF[])src.Clone();
            Array.Sort(arr, delegate (PointF a, PointF b)
            {
                int c = a.X.CompareTo(b.X);
                return c != 0 ? c : a.Y.CompareTo(b.Y);
            });

            var h = new PointF[n * 2];
            int k = 0;
            for (int i = 0; i < n; i++)
            {
                while (k >= 2 && Cross(h[k - 2], h[k - 1], arr[i]) <= 0) k--;
                h[k++] = arr[i];
            }
            for (int i = n - 2, t = k + 1; i >= 0; i--)
            {
                while (k >= t && Cross(h[k - 2], h[k - 1], arr[i]) <= 0) k--;
                h[k++] = arr[i];
            }

            var res = new PointF[Math.Max(3, k - 1)];
            Array.Copy(h, res, k - 1);
            return res;
        }

        private static double Cross(PointF o, PointF a, PointF b)
        {
            return (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);
        }

        private void DrawRingLightGlow(Graphics g)
        {
            var c0 = ProjPoint(_partCx, _partCy, _partZmm);
            double s = PixelScaleAt(_partZmm);
            double r = Math.Max(60.0, PART_W * 0.85 * s);

            using (var pth = new GraphicsPath())
            {
                pth.AddEllipse((float)(c0.X - r), (float)(c0.Y - r), (float)(r * 2), (float)(r * 2));
                using (var br = new PathGradientBrush(pth))
                {
                    br.CenterColor = Color.FromArgb(96, 240, 244, 214);
                    br.SurroundColors = new[] { Color.FromArgb(0, 200, 210, 190) };
                    g.FillPath(br, pth);
                }
            }
        }

        // ---------- 物料（仰视） ----------
        private void DrawPartInImage(Graphics g, double partZ)
        {
            float hw = (float)(PART_W * 0.5), hd = (float)(PART_D * 0.5);

            var pq = new[] { LocalP(-hw, -hd, partZ), LocalP(hw, -hd, partZ), LocalP(hw, hd, partZ), LocalP(-hw, hd, partZ) };
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(pq);
                using (var br = new LinearGradientBrush(RectOf(pq),
                            Color.FromArgb(240, 208, 104), Color.FromArgb(158, 116, 26), 55f))
                    g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(150, 92, 62, 8), 1.4f))
                    g.DrawPath(pen, path);
            }

            // 大孔（螺丝过孔，带沉孔倒角）
            DrawHoleLocal(g, 20.0, 0.0, 6.0, partZ, true);

            // 定位小孔
            DrawHoleLocal(g, -20.0, -10.0, 2.0, partZ, false);
            DrawHoleLocal(g, -20.0, 10.0, 2.0, partZ, false);

            // 方向标记
            var mq = new[] { LocalP(-hw + 4, -hd + 4, partZ), LocalP(-hw + 16, -hd + 4, partZ),
                             LocalP(-hw + 16, -hd + 10, partZ), LocalP(-hw + 4, -hd + 10, partZ) };
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(mq);
                using (var br = new SolidBrush(Color.FromArgb(85, 128, 226))) g.FillPath(br, path);
            }

            // 十字中心
            var c0 = ProjPoint(_partCx, _partCy, partZ);
            using (var pen = new Pen(Color.FromArgb(70, 60, 40, 10), 1f))
            {
                g.DrawLine(pen, c0.X - 10, c0.Y, c0.X + 10, c0.Y);
                g.DrawLine(pen, c0.X, c0.Y - 10, c0.X, c0.Y + 10);
            }
        }

        private void DrawHoleLocal(Graphics g, double lx, double ly, double rMM, double Z, bool big)
        {
            var p = LocalP(lx, ly, Z);
            double s = PixelScaleAt(Z);
            float r = (float)(rMM * s);
            if (r < 0.6f) return;

            if (big)
            {
                using (var br = new SolidBrush(Color.FromArgb(110, 236, 214, 150)))
                    g.FillEllipse(br, p.X - r * 1.5f, p.Y - r * 1.5f, r * 3.0f, r * 3.0f);
                using (var pen = new Pen(Color.FromArgb(130, 118, 88, 40), Math.Max(1f, r * 0.10f)))
                    g.DrawEllipse(pen, p.X - r * 1.5f, p.Y - r * 1.5f, r * 3.0f, r * 3.0f);
            }

            var hr = new RectangleF(p.X - r, p.Y - r, r * 2, r * 2);
            using (var br = new LinearGradientBrush(hr, Color.FromArgb(12, 12, 14), Color.FromArgb(78, 78, 84), 90f))
                g.FillEllipse(br, hr);
            using (var pen = new Pen(Color.FromArgb(160, 205, 210, 220), Math.Max(1f, r * 0.14f)))
                g.DrawArc(pen, p.X - r, p.Y - r, r * 2, r * 2, 195, 130);
            using (var pen = new Pen(Color.FromArgb(110, 18, 18, 20), Math.Max(1f, r * 0.09f)))
                g.DrawArc(pen, p.X - r, p.Y - r, r * 2, r * 2, 15, 130);
        }

        private void DrawLensShading(Graphics g)
        {
            // 暗角是平滑渐变，按 1/8 尺寸画再放大即可，2000 万像素下省大量时间
            int sw = Math.Max(32, _imgW / 8), sh = Math.Max(24, _imgH / 8);
            using (var small = new Bitmap(sw, sh, PixelFormat.Format32bppArgb))
            {
                using (var sg = Graphics.FromImage(small))
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(-sw * 0.25f, -sh * 0.25f, sw * 1.5f, sh * 1.5f);
                    using (var br = new PathGradientBrush(path))
                    {
                        br.CenterColor = Color.FromArgb(0, 0, 0, 0);
                        br.SurroundColors = new[] { Color.FromArgb(190, 0, 0, 0) };
                        br.CenterPoint = new PointF(sw * 0.5f, sh * 0.46f);
                        sg.FillRectangle(br, 0, 0, sw, sh);
                    }
                }

                var old = g.InterpolationMode;
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.DrawImage(small, 0, 0, _imgW, _imgH);
                g.InterpolationMode = old;
            }
        }

        private uint _noiseSeed = 0x9E3779B9u;

        /// <summary>
        /// 离焦模糊：物体偏离焦平面时，镜头在像面形成弥散圆。
        /// 弥散直径 ≈ 4px × |ΔZ| / 景深，按缩放-还原近似高斯模糊。
        /// </summary>
        private void ApplyDefocusBlur(Graphics g, Bitmap bmp, double objZ)
        {
            if (!EnableDefocusBlur) return;

            double dof = _camZ > 300.0 ? UpperDOFMM : LowerDOFMM;   // 按当前是哪台相机取景深
            double focusZ = _camZ > 300.0
                ? (STAGE_TOP + PROD_H + CAL_H)                      // 上相机焦平面：产品2 顶面
                : (_camZ + _teleWD);                                // 下相机焦平面：Z=0 时工件顶面

            double defocus = Math.Abs(objZ - focusZ);
            double blurPx = 4.0 * defocus / Math.Max(0.5, dof);
            if (blurPx < 1.0) return;
            if (blurPx > 6.0) blurPx = 6.0;                         // 封顶，避免糊成一片

            // 用"缩小-放大"近似高斯：k 越大越糊
            int k = (int)Math.Round(1.0 + blurPx * 0.6);
            if (k < 2) k = 2;
            int sw = Math.Max(8, bmp.Width / k), sh = Math.Max(8, bmp.Height / k);

            using (var small = new Bitmap(sw, sh, PixelFormat.Format24bppRgb))
            {
                using (var sg = Graphics.FromImage(small))
                {
                    sg.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    sg.DrawImage(bmp, new Rectangle(0, 0, sw, sh));
                }
                g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                g.DrawImage(small, new Rectangle(0, 0, bmp.Width, bmp.Height));
            }
        }

        private int GaussNoise(int sigma)
        {
            // xorshift32：比 Random.Next 快一个数量级，2000 万像素也扛得住
            _noiseSeed ^= _noiseSeed << 13;
            _noiseSeed ^= _noiseSeed >> 17;
            _noiseSeed ^= _noiseSeed << 5;
            int a = (int)(_noiseSeed & 0xFFFF) * (2 * sigma + 1) >> 16;

            _noiseSeed ^= _noiseSeed << 13;
            _noiseSeed ^= _noiseSeed >> 17;
            _noiseSeed ^= _noiseSeed << 5;
            int b = (int)(_noiseSeed & 0xFFFF) * (2 * sigma + 1) >> 16;

            return (a + b - 2 * sigma) / 2;
        }

        private void AddSensorNoise(Bitmap bmp, int sigma)
        {
            int safeSigma = Math.Min(sigma, 2);
            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var data = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            try
            {
                int stride = data.Stride, w = bmp.Width, h = bmp.Height;
                var buf = new byte[stride * h];
                Marshal.Copy(data.Scan0, buf, 0, buf.Length);

                // 行间互不相关，多核并行加噪声（2000 万像素下很关键）
                System.Threading.Tasks.Parallel.For(0, h, y =>
                {
                    uint seed = (uint)(y * 2654435761u) | 1u;
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        int i = row + x * 3;

                        seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
                        int a = (int)(seed & 0xFFFF) * (2 * safeSigma + 1) >> 16;
                        seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
                        int b = (int)(seed & 0xFFFF) * (2 * safeSigma + 1) >> 16;
                        int n0 = (a + b - 2 * safeSigma) / 2;   // 三角分布，范围 ±sigma

                        // 真实传感器：散粒噪声随亮度增大（近似 Poisson），暗处接近干净。
                        // 这里按亮度把噪声幅度缩放 0.4x（黑）~1.2x（白）
                        int b0 = buf[i], g0 = buf[i + 1], r0 = buf[i + 2];
                        int luma = (r0 * 30 + g0 * 59 + b0 * 11) / 100;
                        int n = n0 * (128 + luma) / 320;

                        int bb = b0 + n, gg = g0 + n, rr = r0 + n;
                        buf[i] = (byte)(bb < 0 ? 0 : bb > 255 ? 255 : bb);
                        buf[i + 1] = (byte)(gg < 0 ? 0 : gg > 255 ? 255 : gg);
                        buf[i + 2] = (byte)(rr < 0 ? 0 : rr > 255 ? 255 : rr);
                    }
                });

                Marshal.Copy(buf, 0, data.Scan0, buf.Length);
            }
            finally { bmp.UnlockBits(data); }
        }

        // ================= 运动 / 配置 =================
        public void ConfigureRange(double xMin, double xMax, double yMin, double yMax, double zMin, double zMax)
        {
            _xMin = Math.Min(xMin, xMax); _xMax = Math.Max(xMin, xMax);
            _yMin = Math.Min(yMin, yMax); _yMax = Math.Max(yMin, yMax);
            _zMin = Math.Min(zMin, zMax); _zMax = Math.Max(zMin, zMax);
            Invalidate();
        }

        public void SetPosition(double x, double y, double z)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetPosition(x, y, z))); return; }
            _curX = _tgtX = Clamp(x, _xMin, _xMax);
            _curY = _tgtY = Clamp(y, _yMin, _yMax);
            _curZ = _tgtZ = Clamp(z, _zMin, _zMax);
            CheckPick();
            CheckPush();
            UpdateButtonStates();
            Invalidate();
        }

        public void SetPosition(double x, double y, double z, double r)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetPosition(x, y, z, r))); return; }
            _curX = _tgtX = Clamp(x, _xMin, _xMax);
            _curY = _tgtY = Clamp(y, _yMin, _yMax);
            _curZ = _tgtZ = Clamp(z, _zMin, _zMax);
            _curR = _tgtR = Clamp(r, _rMin, _rMax);
            CheckPick();
            CheckPush();
            UpdateButtonStates();
            Invalidate();
        }

        public void SetTarget(double x, double y, double z)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetTarget(x, y, z))); return; }
            _tgtX = Clamp(x, _xMin, _xMax);
            _tgtY = Clamp(y, _yMin, _yMax);
            _tgtZ = Clamp(z, _zMin, _zMax);

            if (!SmoothMotion || !IsHandleCreated) { SetPosition(_tgtX, _tgtY, _tgtZ); return; }
            if (!_timer.Enabled) _timer.Start();
            Invalidate();
        }

        public void SetTarget(double x, double y, double z, double r)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetTarget(x, y, z, r))); return; }
            _tgtX = Clamp(x, _xMin, _xMax);
            _tgtY = Clamp(y, _yMin, _yMax);
            _tgtZ = Clamp(z, _zMin, _zMax);
            _tgtR = Clamp(r, _rMin, _rMax);

            if (!SmoothMotion || !IsHandleCreated) { SetPosition(_tgtX, _tgtY, _tgtZ, _tgtR); return; }
            if (!_timer.Enabled) _timer.Start();
            Invalidate();
        }

        public void SetRPosition(double r)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetRPosition(r))); return; }
            _curR = _tgtR = Clamp(r, _rMin, _rMax);
            Invalidate();
        }

        public void SetRTarget(double r)
        {
            if (InvokeRequired) { BeginInvoke((Action)(() => SetRTarget(r))); return; }
            _tgtR = Clamp(r, _rMin, _rMax);

            if (!SmoothMotion || !IsHandleCreated) { SetRPosition(_tgtR); return; }
            if (!_timer.Enabled) _timer.Start();
            Invalidate();
        }

        public void Home() { SetTarget(_xMin, _yMin, _zMin, 0); }

        public void GotoCameraOverWorkpiece()
        {
            SetTarget(WCX - PartOffsetX, WCY - PartOffsetY, _curZ);
        }

        public void ResetView()
        {
            _yaw = Math.PI * 45.0 / 180.0; _pitch = Math.PI * 22.0 / 180.0; _zoom = 1.0;
            _target[0] = MW * 0.5; _target[1] = MD * 0.5; _target[2] = BEAM_Z * 0.5;
            Invalidate();
        }

        private static double Clamp(double v, double lo, double hi) { return v < lo ? lo : v > hi ? hi : v; }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (IsDisposed) { _timer.Stop(); return; }
            double k = MoveSpeed * 0.016;
            if (k <= 0.0001) { _curX = _tgtX; _curY = _tgtY; _curZ = _tgtZ; _curR = _tgtR; _timer.Stop(); Invalidate(); return; }
            if (k > 1.0) k = 1.0;

            _curX += (_tgtX - _curX) * k;
            _curY += (_tgtY - _curY) * k;
            _curZ += (_tgtZ - _curZ) * k;
            _curR += (_tgtR - _curR) * k;

            if (Math.Abs(_tgtX - _curX) < 1e-4 && Math.Abs(_tgtY - _curY) < 1e-4
                && Math.Abs(_tgtZ - _curZ) < 1e-4 && Math.Abs(_tgtR - _curR) < 1e-4)
            {
                _curX = _tgtX; _curY = _tgtY; _curZ = _tgtZ; _curR = _tgtR; _timer.Stop();
            }
            CheckPick();
            CheckPush();
            UpdateButtonStates();
            Invalidate();
        }

        // ================= 鼠标 =================
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e); Focus(); _dragging = true; _lastMouse = e.Location; _dragButton = e.Button;
            Cursor = e.Button == MouseButtons.Left ? Cursors.Hand : Cursors.SizeAll;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e); if (!_dragging) return;
            int dx = e.Location.X - _lastMouse.X; int dy = e.Location.Y - _lastMouse.Y; _lastMouse = e.Location;
            if (_dragButton == MouseButtons.Left) { _yaw += dx * 0.008; _pitch += dy * 0.008; _pitch = Clamp(_pitch, -Math.PI * 10 / 180, Math.PI * 85 / 180); }
            else { double k = 1.0 / Math.Max(0.05, _scale); _target[0] += (_rx * -dx * k) + (_ux * dy * k); _target[1] += (_ry * -dx * k) + (_uy * dy * k); _target[2] += (_rz * -dx * k) + (_uz * dy * k); }
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _dragging = false; Cursor = Cursors.Default; }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); _zoom *= e.Delta > 0 ? 1.12 : 1.0 / 1.12; _zoom = Clamp(_zoom, 0.35, 4.0); Invalidate(); }
        protected override void OnDoubleClick(EventArgs e) { base.OnDoubleClick(e); ResetView(); }

        // ================= 坐标映射 =================
        private double MapX(double v) { return 16 + (v - _xMin) * MM2U; }
        private double MapY(double v) { return 10 + (v - _yMin) * MM2U; }
        private double ZTip(double z) { return ZTIP0 + (z - _zMin) * MM2U; }

        private void UpdateBasis()
        {
            double cp = Math.Cos(_pitch), sp = Math.Sin(_pitch); double cy = Math.Cos(_yaw), sy = Math.Sin(_yaw);
            _dx = cp * cy; _dy = cp * sy; _dz = sp; _rx = sy; _ry = -cy; _rz = 0; _ux = -sp * cy; _uy = -sp * sy; _uz = cp;
        }

        private PointF P(double x, double y, double z)
        {
            double vx = x - _target[0], vy = y - _target[1], vz = z - _target[2];
            double sx = vx * _rx + vy * _ry + vz * _rz; double sy = vx * _ux + vy * _uy + vz * _uz;
            return new PointF(_org.X + (float)(sx * _scale), _org.Y - (float)(sy * _scale));
        }

        private double Depth(double x, double y, double z) { double vx = x - _target[0], vy = y - _target[1], vz = z - _target[2]; return vx * _dx + vy * _dy + vz * _dz; }

        private void RecomputeFit()
        {
            if (Width < 8 || Height < 8) { _fitScale = 1f; return; }
            const double margin = 14.0; double aw = Math.Max(1.0, Width - margin * 2), ah = Math.Max(1.0, Height - margin * 2);
            double[] xs = { -22, MW + 22 }, ys = { -22, MD + 22 }, zs = { -56, MAXZ }; double worst = 0;
            for (int iy = 0; iy < 12; iy++)
            {
                double yaw = iy * Math.PI / 6.0;
                for (int ip = 0; ip < 7; ip++)
                {
                    double pitch = (-10 + ip * 95.0 / 6.0) * Math.PI / 180.0; double cp = Math.Cos(pitch), sp = Math.Sin(pitch);
                    double cy = Math.Cos(yaw), sy = Math.Sin(yaw); double rx = sy, ry = -cy; double ux = -sp * cy, uy = -sp * sy, uz = cp;
                    double minR = 1e9, maxR = -1e9, minU = 1e9, maxU = -1e9;
                    foreach (var x in xs) foreach (var y in ys) foreach (var z in zs)
                            {
                                double vx = x - _target[0], vy = y - _target[1], vz = z - _target[2];
                                double r = vx * rx + vy * ry; double u = vx * ux + vy * uy + vz * uz;
                                if (r < minR) minR = r; if (r > maxR) maxR = r; if (u < minU) minU = u; if (u > maxU) maxU = u;
                            }
                    double ratio = Math.Max((maxR - minR) / aw, (maxU - minU) / ah); if (ratio > worst) worst = ratio;
                }
            }
            if (worst < 1e-6) worst = 1.0; _fitScale = (float)(1.0 / worst);
        }

        private void CalcView() { UpdateBasis(); if (_fitScale <= 0) RecomputeFit(); _scale = _fitScale * (float)_zoom; _org.X = Width * 0.5f; _org.Y = Height * 0.5f; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            if (ClientSize.Width < 8 || ClientSize.Height < 8) return;
            g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (var bg = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)), C_BgTop, C_BgBot, 90f))
                g.FillRectangle(bg, 0, 0, Width, Height);
            CalcView();
            UpdateButtonStates();
            DrawFloor(g); DrawTravel(g); DrawShadow(g); DrawMachine(g); DrawLightEffect(g); DrawBrackets(g); DrawHud(g); DrawPickStatus(g);
        }

        // ================= 3D 场景 =================
        private void DrawFloor(Graphics g)
        {
            var c0 = P(MW * 0.5, MD * 0.5, 0.2);
            double r0 = (MW + MD) * 0.32 * _scale;
            using (var pth = new GraphicsPath())
            {
                pth.AddEllipse((float)(c0.X - r0), (float)(c0.Y - r0 * 0.62), (float)(r0 * 2), (float)(r0 * 1.24));
                using (var br = new PathGradientBrush(pth))
                {
                    br.CenterColor = Color.FromArgb(44, 88, 128, 168);
                    br.SurroundColors = new[] { Color.FromArgb(0, 88, 128, 168) };
                    g.FillPath(br, pth);
                }
            }

            double x0 = -24, x1 = MW + 24, y0 = -24, y1 = MD + 24;
            using (var penA = new Pen(C_FloorA, 1f))
            using (var penB = new Pen(C_FloorB, 1f))
            {
                for (double x = x0; x <= x1 + 0.1; x += 20)
                    g.DrawLine(IsMajor(x) ? penB : penA, P(x, y0, 0), P(x, y1, 0));
                for (double y = y0; y <= y1 + 0.1; y += 20)
                    g.DrawLine(IsMajor(y) ? penB : penA, P(x0, y, 0), P(x1, y, 0));
            }
        }

        private static bool IsMajor(double v) { return ((int)Math.Round(v / 20.0)) % 4 == 0; }

        /// <summary>四轴总体行程：X/Y 行程框 + Z 行程标尺 + 文字。</summary>
        private void DrawTravel(Graphics g)
        {
            double x0 = MapX(_xMin), x1 = MapX(_xMax);
            double y0 = MapY(_yMin), y1 = MapY(_yMax);
            double z = BASE_T + 0.8;

            using (var pen = new Pen(Color.FromArgb(110, 120, 210, 250), 1.2f) { DashStyle = DashStyle.Dash })
                g.DrawPolygon(pen, new[] { P(x0, y0, z), P(x1, y0, z), P(x1, y1, z), P(x0, y1, z) });

            // Z 行程标尺（左下角竖直虚线）
            double zx = x0 + 8, zy = y0 + 8;
            using (var pen = new Pen(Color.FromArgb(120, 196, 148, 255), 1.2f) { DashStyle = DashStyle.Dot })
                g.DrawLine(pen, P(zx, zy, 0), P(zx, zy, MAXZ));

            string txt = string.Format("行程  X {0:0}  Y {1:0}  Z {2:0}  R ±{3:0}",
                _xMax - _xMin, _yMax - _yMin, _zMax - _zMin, _rMax);
            g.DrawString(txt, _fTiny, BrushFor(C_Mark), 18, Height - 42);
        }

        private void DrawShadow(Graphics g)
        {
            double mx = MapX(_curX), my = MapY(_curY);
            var pts = new PointF[20]; double r = 26;
            for (int i = 0; i < pts.Length; i++) { double a = i * Math.PI * 2 / pts.Length; pts[i] = P(mx + Math.Cos(a) * r, my + Math.Sin(a) * r, BASE_T + 0.3); }
            using (var path = new GraphicsPath()) { path.AddPolygon(pts); using (var br = new SolidBrush(Color.FromArgb(80, 0, 0, 0))) g.FillPath(br, path); }
        }

        private void DrawLightEffect(Graphics g)
        {
            double zCam = CAM_LENS_TOP;
            double zPart = ZTip(_curZ) - PART_H * MM2U;
            if (zPart <= zCam + 2) return;

            double camX = MapX(WCX), camY = MapY(WCY);
            double rBot = 17, rTop = 44;

            var pTopL = P(camX - rTop, camY - rTop, zPart);
            var pTopR = P(camX + rTop, camY + rTop, zPart);
            var pBotL = P(camX - rBot, camY - rBot, zCam);
            var pBotR = P(camX + rBot, camY + rBot, zCam);

            using (var brush = new LinearGradientBrush(pBotL, pTopL,
                        Color.FromArgb(52, 240, 244, 210), Color.FromArgb(0, 240, 244, 210)))
                g.FillPolygon(brush, new[] { pBotL, pBotR, pTopR, pTopL });

            var ring = new PointF[20];
            for (int i = 0; i < 20; i++)
            {
                double a = i * Math.PI * 2 / 20;
                ring[i] = P(camX + Math.Cos(a) * rBot, camY + Math.Sin(a) * rBot, zCam);
            }
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(ring);
                using (var b = new SolidBrush(Color.FromArgb(70, 236, 240, 210))) g.FillPath(b, path);
                using (var p = new Pen(Color.FromArgb(160, 250, 252, 225), 1.2f)) g.DrawPath(p, path);
            }
        }

        private void DrawMachine(Graphics g)
        {
            double mx = MapX(_curX), my = MapY(_curY);
            double zt = ZTip(_curZ);
            const double xL = 12, xR = MW - 12;
            _faces.Clear();
            UpdatePartPose();

            // 底座
            AddBox(-22, -22, -14, MW + 44, MD + 44, 14, C_BasePlate);
            AddBox(-22, -22, -0.8, MW + 44, MD + 44, 0.8, C_BaseEdge);

            // ===== 放料平台（机台右侧）=====
            double plx0 = MapX(PLACE_X - PLACE_W * 0.5), plx1 = MapX(PLACE_X + PLACE_W * 0.5);
            double ply0 = MapY(PLACE_Y - PLACE_D * 0.5), ply1 = MapY(PLACE_Y + PLACE_D * 0.5);
            double plTop = PLACE_TOP * MM2U;
            double plateT = 10;
            double pccx = (plx0 + plx1) * 0.5, pccy = (ply0 + ply1) * 0.5;

            // 底座
            AddBox(plx0 - 12, ply0 - 12, 0, (plx1 - plx0) + 24, (ply1 - ply0) + 24, 8, C_PlaceBody);
            // 立柱
            AddBox(pccx - 15, pccy - 13, 8, 30, 26, plTop - plateT - 8, C_PlaceBody);
            // 台面
            AddBox(plx0 - 8, ply0 - 8, plTop - plateT, (plx1 - plx0) + 16, (ply1 - ply0) + 16, plateT, C_PlaceTop);

            // ===== 放料平台（左侧）+ 产品2 =====
            double sx0 = MapX(STAGE_X - STAGE_W * 0.5), sx1 = MapX(STAGE_X + STAGE_W * 0.5);
            double sy0 = MapY(STAGE_Y - STAGE_D * 0.5), sy1 = MapY(STAGE_Y + STAGE_D * 0.5);
            double stTop = STAGE_TOP * MM2U;
            double stPlate = 10;
            double scx = (sx0 + sx1) * 0.5, scy = (sy0 + sy1) * 0.5;

            AddBox(sx0 - 12, sy0 - 12, 0, (sx1 - sx0) + 24, (sy1 - sy0) + 24, 8, C_PlaceBody);
            AddBox(scx - 18, scy - 16, 8, 36, 32, stTop - stPlate - 8, C_PlaceBody);
            AddBox(sx0 - 4, sy0 - 4, stTop - stPlate, (sx1 - sx0) + 8, (sy1 - sy0) + 8, stPlate, C_PlaceTop);

            // 产品2
            double prx = MapX(STAGE_X + _prodOffX), pry = MapY(STAGE_Y + _prodOffY);
            AddRotBox(prx, pry, stTop, PROD_W * MM2U, PROD_D * MM2U, PROD_H * MM2U, _prodOffR, C_Product);

            // 产品2 的 3 个 mark 点
            double mfx = PROD_W * 0.36, mfy = PROD_D * 0.33;
            AddMarkDot(prx, pry, -mfx, -mfy, _prodOffR, stTop + PROD_H * MM2U);
            AddMarkDot(prx, pry, mfx, -mfy, _prodOffR, stTop + PROD_H * MM2U);
            AddMarkDot(prx, pry, -mfx, mfy, _prodOffR, stTop + PROD_H * MM2U);

            // 标定片
            if (_calPlaced || _calHeld)
                AddCalPlate3D(MapX(_calX), MapY(_calY), _calZ * MM2U, _calR);

            // ===== 上相机（门架式，高于四轴）=====
            AddUpperCamera();


            // 两侧机架 + 导轨 + Y 滑块（沿用原模型结构）
            AddFrame(xL);
            AddFrame(xR);
            AddBox(xL - 3, 4, RAIL_TOP, 6, MD - 8, 6, C_Rail);
            AddBox(xR - 3, 4, RAIL_TOP, 6, MD - 8, 6, C_Rail);
            AddBox(xL - 8, my - 8, RAIL_TOP + 6, 16, 16, 12, C_Head);
            AddBox(xR - 8, my - 8, RAIL_TOP + 6, 16, 16, 12, C_Head);

            // 横梁 + 盖条
            AddBox(2, my - 8, BEAM_Z, MW - 4, 16, 16, C_Rail);
            AddBox(2, my - 8, BEAM_Z + 16, MW - 4, 16, 2, C_HeadTop);

            // X 滑座
            double carZ = BEAM_Z + 16;
            AddBox(mx - 20, my - 16, carZ, 40, 32, 16, C_Head);
            AddBox(mx - 20, my - 16, carZ + 16, 40, 32, 3, C_HeadTop);

            // Z 立柱
            double colTop = carZ + 2;
            double colBot = zt + NOZ_LEN + PLATE_T + MOTOR_H;
            if (colTop > colBot)
                AddBox(mx - 13, my - 13, colBot, 26, 26, colTop - colBot, C_Column);

            // R 电机
            double motorZ0 = zt + NOZ_LEN + PLATE_T;
            AddCylinder(mx, my, motorZ0, motorZ0 + MOTOR_H, MOTOR_R, C_Motor, 18);
            AddCylinder(mx, my, motorZ0 + MOTOR_H - 4, motorZ0 + MOTOR_H, MOTOR_R * 0.64, C_Rail, 14);

            // 吸嘴盘
            double plateZ0 = zt + NOZ_LEN;
            AddCylinder(mx, my, plateZ0, plateZ0 + PLATE_T, PLATE_R, C_Rail, 20);

            // 三个吸嘴
            double rad = _curR * Math.PI / 180.0;
            for (int k = 0; k < 3; k++)
            {
                double a = rad + k * Math.PI * 2.0 / 3.0;
                double nx = mx + R_NOZ_MM * MM2U * Math.Cos(a);
                double ny = my + R_NOZ_MM * MM2U * Math.Sin(a);
                AddCylinder(nx, ny, zt + 1.6, plateZ0 + 0.2, 3.6, C_Nozzle, 12);
                AddCylinder(nx, ny, zt, zt + 1.6, 2.4, C_NozzleTip, 12);
            }

            // 旋转标记
            double ix = mx + 11.0 * Math.Cos(rad), iy = my + 11.0 * Math.Sin(rad);
            AddRotBox(ix, iy, plateZ0 + PLATE_T, 4.5, 2.0, 1.0, _curR, C_Index);

            // 物料（按当前位姿绘制：吸嘴上 or 平台上）
            double px = MapX(_partCx);
            double py = MapY(_partCy);
            double partZ0 = (_partZmm - PART_H) * MM2U;

            AddRotBox(px, py, partZ0, PART_W * MM2U, PART_D * MM2U, PART_H * MM2U, _partAng, C_Workpiece);
            AddRotBox(px - 24.0 * MM2U, py - 24.0 * MM2U, partZ0 + PART_H * MM2U + 0.02,
                      12.0 * MM2U, 6.0 * MM2U, 0.25, _partAng, C_PartMark);

            // 下相机（机台中心）
            AddCameraStation();

            // 拖链
            DrawCableChain(g, mx + 20, my, carZ + 20, xR - 14, MD * 0.5, FRAME_H + 12);

            _faces.Sort(CompareFaces);
            foreach (var f in _faces) DrawFace(g, f);

            // 标准放料 mark（画在台面之上）
            DrawPlaceMark(g, plx0 - 8, ply0 - 8, plx1 + 8, ply1 + 8, plTop + 0.25);

            DrawTag(g, "X", P(mx - 24, -18, carZ + 24), C_X);
            DrawTag(g, "Y", P(xL - 22, my - 18, FRAME_H - 16), C_Y);
            DrawTag(g, "Z", P(mx + 24, my + 16, zt + 30), C_Z);
            DrawTag(g, "R", P(mx + 24, my + 16, motorZ0 + 6), C_R);
        }

        private void AddMarkDot(double cx, double cy, double lx, double ly, double angDeg, double z)
        {
            double rad = angDeg * Math.PI / 180.0, c = Math.Cos(rad), s = Math.Sin(rad);
            double x = cx + lx * c - ly * s, y = cy + lx * s + ly * c;
            AddCylinder(x, y, z, z + 0.25, 2.2, Color.FromArgb(235, 235, 228), 10);
            AddCylinder(x, y, z + 0.25, z + 0.35, 1.2, Color.FromArgb(30, 30, 30), 10);
        }

        /// <summary>在标定片上贴一块图案（cx/cy 为模型坐标，lx/ly 为 mm 局部坐标）。</summary>
        private void AddQuad(double cx, double cy, double lx0, double ly0, double lx1, double ly1, double angDeg, double z, Color c, double nz)
        {
            double rad = angDeg * Math.PI / 180.0, co = Math.Cos(rad), si = Math.Sin(rad);
            var lx = new double[] { lx0, lx1, lx1, lx0 };
            var ly = new double[] { ly0, ly0, ly1, ly1 };
            var xs = new double[4]; var ys = new double[4];
            for (int i = 0; i < 4; i++)
            {
                xs[i] = cx + (lx[i] * co - ly[i] * si) * MM2U;
                ys[i] = cy + (lx[i] * si + ly[i] * co) * MM2U;
            }
            AddFace(new double[] { xs[0], ys[0], z }, new double[] { xs[1], ys[1], z },
                    new double[] { xs[2], ys[2], z }, new double[] { xs[3], ys[3], z }, 0, 0, nz, c);
        }

        private void AddCalPlate3D(double cx, double cy, double z, double ang)
        {
            AddRotBox(cx, cy, z, CAL_W * MM2U, CAL_D * MM2U, CAL_H * MM2U, ang, C_CalPlate);

            double zTop = z + CAL_H * MM2U + 0.05;
            double zBot = z - 0.05;

            // 正反两面同样图案（透明标定片）：上相机看上面，下相机看下面 → 方向相反
            for (int face = 0; face < 2; face++)
            {
                double zf = face == 0 ? zTop : zBot;
                double nz = face == 0 ? 1 : -1;

                double cw = CAL_W / CAL_NX, ch = CAL_D / CAL_NY;
                for (int i = 0; i < CAL_NX; i++)
                    for (int j = 0; j < CAL_NY; j++)
                    {
                        if (((i + j) & 1) == 0) continue;
                        double x0 = -CAL_W / 2 + i * cw, y0 = -CAL_D / 2 + j * ch;
                        AddQuad(cx, cy, x0, y0, x0 + cw, y0 + ch, ang, zf, C_CalDark, nz);
                    }

                // 二维码（正面在左上，反面因镜像出现在另一侧）
                AddQuad(cx, cy, -CAL_W / 2 + 8, -CAL_D / 2 + 8, -CAL_W / 2 + 30, -CAL_D / 2 + 30, ang, zf, C_CalDark, nz);
            }
        }

        private void AddUpperCamera()
        {
            double ucx = MapX(UCAM_X), ucy = MapY(UCAM_Y);
            double yA = MapY(-40), yB = MapY(440);
            const double topZ = 400;

            AddBox(ucx - 9, yA - 9, 0, 18, 18, topZ, C_Frame);
            AddBox(ucx - 9, yB - 9, 0, 18, 18, topZ, C_Frame);
            AddBox(ucx - 12, yA - 9, topZ, 24, (yB - yA) + 18, 14, C_Frame);

            AddBox(ucx - 6, ucy - 6, topZ - 14, 12, 12, 14, C_Head);
            AddBox(ucx - 13, ucy - 13, 380, 26, 26, 18, C_UCam);
            AddCylinder(ucx, ucy, 374, 380, 7, C_CamLens, 16);
            AddCylinder(ucx, ucy, 373, 374, 8.5, C_CamGlass, 16);
        }

        /// <summary>标准放料 mark：白色中空矩形（以此作为对位 mark）。</summary>
        private void DrawPlaceMark(Graphics g, double x0, double y0, double x1, double y1, double z)
        {
            double cx = (x0 + x1) * 0.5, cy = (y0 + y1) * 0.5;
            double hw = PART_W * 0.5 * MM2U, hd = PART_D * 0.5 * MM2U;

            // 白色中空矩形（只画边框、不填充）
            using (var pen = new Pen(Color.White, 2f))
            {
                g.DrawPolygon(pen, new[]
                {
                    P(cx - hw, cy - hd, z), P(cx + hw, cy - hd, z),
                    P(cx + hw, cy + hd, z), P(cx - hw, cy + hd, z)
                });
            }

            var tp = P(cx + hw + 6, cy - hd - 8, z);
            g.DrawString("STD", _fTiny, BrushFor(C_Mark), tp.X, tp.Y);
        }

        /// <summary>相机站：完整坐在机台中心（机身 + 镜头筒 + 环形光源 + 线缆）。</summary>
        private void AddCameraStation()
        {
            double cx = MapX(WCX), cy = MapY(WCY);

            // 安装底板
            AddBox(cx - 30, cy - 30, 0, 60, 60, 4, C_CamBody);
            AddBox(cx - 26, cy - 26, 4, 52, 52, 2, C_BaseEdge);

            // 机身
            AddBox(cx - 21, cy - 21, 6, 42, 42, 18, C_CamBody);

            // 机身散热槽
            for (int i = 0; i < 3; i++)
                AddBox(cx - 21.4, cy - 15 + i * 11, 8, 42.8, 3.2, 14, C_CamLens);

            // 卡口
            AddBox(cx - 14, cy - 14, 24, 28, 28, 3, C_CamLens);

            // 镜头筒（调焦环 + 前组）
            AddCylinder(cx, cy, 27, 30, 10, C_CamLens, 20);
            AddCylinder(cx, cy, 30, 31.5, 12, C_CamRing, 20);
            AddCylinder(cx, cy, 31.5, CAM_LENS_TOP - 0.6, 11, C_CamLens, 20);

            // 前镜片
            AddCylinder(cx, cy, CAM_LENS_TOP - 0.6, CAM_LENS_TOP, 9.5, C_CamGlass, 20);

            // 环形光源（外壳 + 均光片）
            AddRing(cx, cy, CAM_LENS_TOP - 0.4, 12.5, 21.0, C_CamBody);
            AddRing(cx, cy, CAM_LENS_TOP + 0.2, 13.0, 20.4, C_RingLight);

            // 12 颗 LED
            for (int i = 0; i < 12; i++)
            {
                double a = i * Math.PI * 2 / 12;
                double lx = cx + 16.6 * Math.Cos(a), ly = cy + 16.6 * Math.Sin(a);
                AddRotBox(lx, ly, CAM_LENS_TOP + 0.6, 3.0, 2.2, 0.6, a * 180.0 / Math.PI, C_Led);
            }

            // 出线
            AddBox(cx + 21, cy - 4, 7, 34, 8, 4, C_Cable);
        }

        private void AddRing(double cx, double cy, double z, double rIn, double rOut, Color c)
        {
            const int seg = 20;
            for (int i = 0; i < seg; i++)
            {
                double a0 = i * Math.PI * 2 / seg, a1 = (i + 1) * Math.PI * 2 / seg;
                double c0 = Math.Cos(a0), s0 = Math.Sin(a0), c1 = Math.Cos(a1), s1 = Math.Sin(a1);

                AddFace(new double[] { cx + rIn * c0, cy + rIn * s0, z }, new double[] { cx + rOut * c0, cy + rOut * s0, z },
                        new double[] { cx + rOut * c1, cy + rOut * s1, z }, new double[] { cx + rIn * c1, cy + rIn * s1, z },
                        0, 0, 1, c);
            }
        }

        /// <summary>立柱 + 横撑 + 顶板（与原 Axis3DView 一致的结构）。</summary>
        private void AddFrame(double cx)
        {
            AddBox(cx - 7, 2, 0, 14, 14, FRAME_H, C_Frame);
            AddBox(cx - 7, MD - 16, 0, 14, 14, FRAME_H, C_Frame);
            AddBox(cx - 7, 2, FRAME_H * 0.48, 14, MD - 18, 9, C_FrameDark);
            AddBox(cx - 10, -6, FRAME_H, 20, MD + 12, 8, C_Frame);
            AddBox(cx - 10, -6, FRAME_H + 8, 20, MD + 12, 2, C_FrameDark);
        }

        private void DrawCableChain(Graphics g, double x0, double y0, double z0, double x1, double y1, double z1)
        {
            const int n = 16;
            var pts = new PointF[n + 1];
            for (int i = 0; i <= n; i++)
            {
                double t = (double)i / n;
                double x = x0 + (x1 - x0) * t;
                double y = y0 + (y1 - y0) * t;
                double z = z0 + (z1 - z0) * t - Math.Sin(t * Math.PI) * 18;
                pts[i] = P(x, y, z);
            }
            using (var pen = new Pen(C_Cable, 5f) { LineJoin = LineJoin.Round })
                g.DrawLines(pen, pts);
            using (var pen = new Pen(Color.FromArgb(110, 78, 86, 96), 1.3f) { LineJoin = LineJoin.Round })
                g.DrawLines(pen, pts);
        }

        // ================= 几何体 =================
        private void AddBox(double x, double y, double z, double w, double d, double h, Color c)
        {
            double x1 = x + w, y1 = y + d, z1 = z + h;
            AddFace(new double[] { x, y, z1 }, new double[] { x1, y, z1 }, new double[] { x1, y1, z1 }, new double[] { x, y1, z1 }, 0, 0, 1, c);
            AddFace(new double[] { x, y, z }, new double[] { x1, y, z }, new double[] { x1, y1, z }, new double[] { x, y1, z }, 0, 0, -1, c);
            AddFace(new double[] { x1, y, z }, new double[] { x1, y1, z }, new double[] { x1, y1, z1 }, new double[] { x1, y, z1 }, 1, 0, 0, c);
            AddFace(new double[] { x, y, z }, new double[] { x, y1, z }, new double[] { x, y1, z1 }, new double[] { x, y, z1 }, -1, 0, 0, c);
            AddFace(new double[] { x1, y1, z }, new double[] { x, y1, z }, new double[] { x, y1, z1 }, new double[] { x1, y1, z1 }, 0, 1, 0, c);
            AddFace(new double[] { x, y, z }, new double[] { x1, y, z }, new double[] { x1, y, z1 }, new double[] { x, y, z1 }, 0, -1, 0, c);
        }

        private void AddRotBox(double cx, double cy, double z, double w, double d, double h, double deg, Color c)
        {
            double rad = deg * Math.PI / 180.0, co = Math.Cos(rad), si = Math.Sin(rad);
            double hw = w * 0.5, hd = d * 0.5;
            var X = new double[4]; var Y = new double[4];
            double[] lx = { -hw, hw, hw, -hw };
            double[] ly = { -hd, -hd, hd, hd };
            for (int i = 0; i < 4; i++)
            {
                X[i] = cx + lx[i] * co - ly[i] * si;
                Y[i] = cy + lx[i] * si + ly[i] * co;
            }

            double z1 = z + h;
            AddFace(new double[] { X[0], Y[0], z1 }, new double[] { X[1], Y[1], z1 }, new double[] { X[2], Y[2], z1 }, new double[] { X[3], Y[3], z1 }, 0, 0, 1, c);
            AddFace(new double[] { X[0], Y[0], z }, new double[] { X[1], Y[1], z }, new double[] { X[2], Y[2], z }, new double[] { X[3], Y[3], z }, 0, 0, -1, c);

            for (int i = 0; i < 4; i++)
            {
                int j = (i + 1) % 4;
                double ex = X[j] - X[i], ey = Y[j] - Y[i];
                double len = Math.Sqrt(ex * ex + ey * ey); if (len < 1e-9) continue;

                double nx = ey / len, ny = -ex / len;
                double mxp = (X[i] + X[j]) * 0.5 - cx, myp = (Y[i] + Y[j]) * 0.5 - cy;
                if (nx * mxp + ny * myp < 0) { nx = -nx; ny = -ny; }

                AddFace(new double[] { X[i], Y[i], z }, new double[] { X[j], Y[j], z },
                        new double[] { X[j], Y[j], z1 }, new double[] { X[i], Y[i], z1 }, nx, ny, 0, c);
            }
        }

        private void AddCylinder(double cx, double cy, double z0, double z1, double r, Color c, int seg)
        {
            if (seg < 6) seg = 6;
            var X = new double[seg]; var Y = new double[seg];
            for (int i = 0; i < seg; i++)
            {
                double a = i * Math.PI * 2 / seg;
                X[i] = cx + r * Math.Cos(a);
                Y[i] = cy + r * Math.Sin(a);
            }

            for (int i = 0; i < seg; i++)
            {
                int j = (i + 1) % seg;
                double ax = (X[i] + X[j]) * 0.5 - cx, ay = (Y[i] + Y[j]) * 0.5 - cy;
                double len = Math.Sqrt(ax * ax + ay * ay); if (len < 1e-9) continue;
                AddFace(new double[] { X[i], Y[i], z0 }, new double[] { X[j], Y[j], z0 },
                        new double[] { X[j], Y[j], z1 }, new double[] { X[i], Y[i], z1 }, ax / len, ay / len, 0, c);

                AddFace(new double[] { cx, cy, z1 }, new double[] { X[i], Y[i], z1 }, new double[] { X[j], Y[j], z1 }, new double[] { cx, cy, z1 }, 0, 0, 1, c);
                AddFace(new double[] { cx, cy, z0 }, new double[] { X[i], Y[i], z0 }, new double[] { X[j], Y[j], z0 }, new double[] { cx, cy, z0 }, 0, 0, -1, c);
            }
        }

        private void AddFace(double[] p0, double[] p1, double[] p2, double[] p3, double nx, double ny, double nz, Color baseColor)
        {
            double facing = nx * _dx + ny * _dy + nz * _dz; if (facing <= 0.002) return;
            double diff = nx * Lx + ny * Ly + nz * Lz; if (diff < 0) diff = 0;
            double shade = 0.55 + 0.55 * diff; if (shade > 1.12) shade = 1.12;

            var col = Shade(baseColor, (float)shade);
            var a = P(p0[0], p0[1], p0[2]); var b = P(p1[0], p1[1], p1[2]);
            var c = P(p2[0], p2[1], p2[2]); var e = P(p3[0], p3[1], p3[2]);

            double depth = (Depth(p0[0], p0[1], p0[2]) + Depth(p1[0], p1[1], p1[2]) + Depth(p2[0], p2[1], p2[2]) + Depth(p3[0], p3[1], p3[2])) * 0.25;
            _faces.Add(new Face
            {
                A = a,
                B = b,
                C = c,
                D = e,
                Color = col,
                Edge = Shade(baseColor, (float)(shade * 0.55)),
                Depth = depth,
                Spec = nz > 0.9
            });
        }

        private static int CompareFaces(Face a, Face b) { return a.Depth.CompareTo(b.Depth); }

        private void DrawFace(Graphics g, Face f)
        {
            using (var path = new GraphicsPath())
            {
                path.AddPolygon(new[] { f.A, f.B, f.C, f.D });
                g.FillPath(BrushFor(f.Color), path);
                g.DrawPath(PenFor(f.Edge), path);

                if (f.Spec)
                {
                    var b = path.GetBounds();
                    if (b.Width > 3f && b.Height > 3f)
                    {
                        g.SetClip(path, CombineMode.Intersect);
                        var c = new PointF(b.Left + b.Width * 0.30f, b.Top + b.Height * 0.22f);
                        float rr = Math.Max(b.Width, b.Height) * 0.55f;
                        using (var pth = new GraphicsPath())
                        {
                            pth.AddEllipse(c.X - rr, c.Y - rr, rr * 2f, rr * 2f);
                            using (var br = new PathGradientBrush(pth))
                            {
                                br.CenterColor = Color.FromArgb(42, 255, 255, 255);
                                br.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                                g.FillPath(br, pth);
                            }
                        }
                        g.ResetClip();
                    }
                }
            }
        }

        private void DrawTag(Graphics g, string text, PointF p, Color color)
        {
            g.DrawString(text, _fLabel, BrushFor(Color.FromArgb(190, 0, 0, 0)), p.X + 1f, p.Y + 1f);
            g.DrawString(text, _fLabel, BrushFor(color), p.X, p.Y);
        }

        private void DrawBrackets(Graphics g)
        {
            using (var pen = new Pen(Color.FromArgb(46, 96, 168, 210), 1.5f))
            {
                int m = 8, L = 22;
                g.DrawLine(pen, m, m, m + L, m); g.DrawLine(pen, m, m, m, m + L);
                g.DrawLine(pen, Width - m, m, Width - m - L, m); g.DrawLine(pen, Width - m, m, Width - m, m + L);
                g.DrawLine(pen, m, Height - m, m + L, Height - m); g.DrawLine(pen, m, Height - m, m, Height - m - L);
                g.DrawLine(pen, Width - m, Height - m, Width - m - L, Height - m); g.DrawLine(pen, Width - m, Height - m, Width - m, Height - m - L);
            }
        }

        private void DrawHud(Graphics g)
        {
            int x = 16, y = 16, w = 206, h = 148;
            var rect = new Rectangle(x, y, w, h);
            using (var path = RoundRect(rect, 8))
            {
                using (var br = new LinearGradientBrush(rect, Color.FromArgb(234, 29, 36, 46), Color.FromArgb(234, 13, 17, 22), 90f)) g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(72, 84, 104, 128), 1f)) g.DrawPath(pen, path);
            }
            g.DrawString("XYRZ SIMULATOR", _fTiny, BrushFor(C_TextDim), x + 12, y + 8);
            DrawHudRow(g, "X", _curX, _xMin, _xMax, C_X, x + 12, y + 26);
            DrawHudRow(g, "Y", _curY, _yMin, _yMax, C_Y, x + 12, y + 50);
            DrawHudRow(g, "Z", _curZ, _zMin, _zMax, C_Z, x + 12, y + 74);
            DrawHudRow(g, "R", _curR, _rMin, _rMax, C_R, x + 12, y + 98);

            string vac = VacuumOn ? "ON" : "OFF";
            string hold = _partHeld ? "吸嘴" : "平台";
            g.DrawString("真空 " + vac, _fTiny, BrushFor(VacuumOn ? C_Y : C_TextDim), x + 12, y + 122);
            g.DrawString("工件 " + hold, _fTiny, BrushFor(_partHeld ? C_Workpiece : C_Text), x + 96, y + 122);

            g.DrawString("左键旋转 · 滚轮缩放 · 右键平移 · 双击复位", _fHint, BrushFor(C_TextDim), 18, Height - 24);
        }

        /// <summary>取放仿真状态面板。</summary>
        private void DrawPickStatus(Graphics g)
        {
            int x = 16, y = 174, w = 206, h = 162;      // 原 140，加高容纳第三行
            var rect = new Rectangle(x, y, w, h);

            using (var path = RoundRect(rect, 8))
            {
                using (var br = new LinearGradientBrush(rect, Color.FromArgb(234, 29, 36, 46), Color.FromArgb(234, 13, 17, 22), 90f))
                    g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(72, 84, 104, 128), 1f))
                    g.DrawPath(pen, path);
            }

            g.DrawString("取放仿真状态", _fTiny, BrushFor(C_TextDim), x + 12, y + 8);

            // 吸气
            g.DrawString("吸气:", _fLabel, BrushFor(C_Text), x + 12, y + 28);
            g.DrawString(VacuumOn ? "打开" : "关闭", _fLabel,
                BrushFor(VacuumOn ? C_Y : C_TextDim), x + 66, y + 28);

            // 吸附
            g.DrawString("吸附:", _fLabel, BrushFor(C_Text), x + 12, y + 50);
            g.DrawString(_partHeld ? "已吸住工件" : (_calHeld ? "已吸住标定片" : "未吸住"), _fLabel,
                BrushFor((_partHeld || _calHeld) ? C_Y : C_TextDim), x + 66, y + 50);

            // 接触
            bool touching = IsTouchingPart() || IsTouchingCal();
            Color cTouch = touching ? Color.FromArgb(255, 200, 90) : C_TextDim;
            g.DrawString("接触:", _fLabel, BrushFor(C_Text), x + 12, y + 72);
            g.DrawString(touching ? "接触中" : "未接触", _fLabel, BrushFor(cTouch), x + 66, y + 72);

            // 偏差：取料平台（黄色工件 vs 取料标准位 PLACE）
            double devX = _partCx - PLACE_X;
            double devY = _partCy - PLACE_Y;
            double devR = _partAng;

            g.DrawString("取料平台:", _fLabel, BrushFor(C_Text), x + 12, y + 94);
            string dev = "X" + devX.ToString("+0.0;-0.0;0.0")
                       + " Y" + devY.ToString("+0.0;-0.0;0.0")
                       + " R" + devR.ToString("+0.0;-0.0;0.0");
            g.DrawString(dev, _fLabel, BrushFor(C_Mark), x + 76, y + 94);

            // 偏差：放料平台（黄色工件 vs 白色矩形框；白色矩形框跟随产品2 当前位置）
            double sdevX = _partCx - (STAGE_X + _prodOffX);
            double sdevY = _partCy - (STAGE_Y + _prodOffY);
            double sdevR = _partAng - _prodOffR;

            g.DrawString("放料平台:", _fLabel, BrushFor(C_Text), x + 12, y + 116);
            string sdev = "X" + sdevX.ToString("+0.0;-0.0;0.0")
                        + " Y" + sdevY.ToString("+0.0;-0.0;0.0")
                        + " R" + sdevR.ToString("+0.0;-0.0;0.0");
            g.DrawString(sdev, _fLabel, BrushFor(Color.FromArgb(120, 210, 160)), x + 76, y + 116);

            // 偏差：产品2（产品 vs 放料平台标准位 STAGE）
            g.DrawString("产品偏差:", _fLabel, BrushFor(C_Text), x + 12, y + 138);
            string pdev = "X" + _prodOffX.ToString("+0.0;-0.0;0.0")
                        + " Y" + _prodOffY.ToString("+0.0;-0.0;0.0")
                        + " R" + _prodOffR.ToString("+0.0;-0.0;0.0");
            g.DrawString(pdev, _fLabel, BrushFor(Color.FromArgb(255, 190, 100)), x + 76, y + 138);
        }

        private void DrawHudRow(Graphics g, string name, double v, double min, double max, Color col, float x, float y)
        {
            FillCircle(g, new PointF(x + 3, y + 8), 3f, col);
            g.DrawString(name, _fLabel, BrushFor(C_Text), x + 12, y + 1);
            g.DrawString(v.ToString("F3"), _fValue, BrushFor(col), x + 30, y - 3);
            float bx = x + 126, by = y + 6, bw = 58, bh = 4;
            g.FillRectangle(BrushFor(Color.FromArgb(46, 255, 255, 255)), bx, by, bw, bh);
            double t = max > min ? (v - min) / (max - min) : 0;
            t = Math.Max(0, Math.Min(1, t));
            g.FillRectangle(BrushFor(col), bx, by, (float)(bw * t), bh);
        }

        private SolidBrush BrushFor(Color c) { int key = c.ToArgb(); SolidBrush b; if (!_brushes.TryGetValue(key, out b)) { b = new SolidBrush(c); _brushes[key] = b; } return b; }
        private Pen PenFor(Color c) { int key = c.ToArgb(); Pen p; if (!_pens.TryGetValue(key, out p)) { p = new Pen(c, 0.9f); p.LineJoin = LineJoin.Round; _pens[key] = p; } return p; }
        private void FillCircle(Graphics g, PointF c, float r, Color color) { if (r <= 0.3f) return; g.FillEllipse(BrushFor(color), c.X - r, c.Y - r, r * 2, r * 2); }
        private static Color Shade(Color c, float f) { return Color.FromArgb(c.A, (int)Math.Min(255, c.R * f), (int)Math.Min(255, c.G * f), (int)Math.Min(255, c.B * f)); }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            var p = new GraphicsPath(); int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }

        private struct Face
        {
            public PointF A, B, C, D;
            public Color Color;
            public Color Edge;
            public double Depth;
            public bool Spec;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_timer != null) { _timer.Stop(); _timer.Dispose(); }
                if (_camTimer != null) { _camTimer.Stop(); _camTimer.Dispose(); }
                foreach (var b in _brushes.Values) b.Dispose();
                foreach (var p in _pens.Values) p.Dispose();
                _brushes.Clear(); _pens.Clear();
                _fLabel.Dispose(); _fValue.Dispose(); _fTiny.Dispose(); _fHint.Dispose(); _fCamBtn.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
