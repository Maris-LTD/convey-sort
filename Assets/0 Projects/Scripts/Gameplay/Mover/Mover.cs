using System;
using BallSort.GameData;
using BallSort.Gameplay.Services;

namespace BallSort.Gameplay
{
    public class Mover
    {
        public MoverData Data { get; private set; }
        public int LinkedTrack { get; set; }
        public Func<Holder> GetHolder { get; set; }
        
        public event Action<bool> OnClickableChanged; 
        public event Action<Mover> OnClicked;
        
        private readonly System.Collections.Generic.List<IMoverModifier> _modifiers = new();
        public System.Collections.Generic.IReadOnlyList<IMoverModifier> Modifiers => _modifiers;
        
        public event Action OnStateChanged;

        private bool _canClick;
        private IGameStatusService _gameStatusService;
        
        public bool CanClick
        {
            get
            {
                bool result = _canClick;
                var holder = GetHolder?.Invoke();
                
                if (holder != null)
                {
                    if (holder.IsHolderFocus) return false;
                    
                    foreach (var mod in holder.Modifiers)
                    {
                        result = mod.ModifyCanClickMover(this, result);
                    }
                }

                foreach (var mod in _modifiers)
                {
                    result = mod.ModifyCanClick(result);
                }
                return result;
            }
        }

        public bool CanShuffle
        {
            get
            {
                bool result = true;
                foreach (var modifier in _modifiers)
                {
                    result = modifier.ModifyCanShuffle(result);
                }

                return result;
            }
        }

        public int ColorId
        {
            get
            {
                // Các lớp che (Camouflage/Hidden) xếp chồng nhau: chỉ lớp ngoài cùng có hiệu lực, nên
                // giải theo MaskLayer chứ không fold theo thứ tự metaData (đảo thứ tự sẽ ra 2 kết quả).
                var mask = OutermostActiveMask();
                if (mask != null) return mask.MaskedColorId;

                int color = TrueColorId;
                foreach (var mod in _modifiers)
                {
                    color = mod.ModifyColorId(color);
                }
                return color;
            }
        }

        // Dải khoá riêng cho ball đang mang lớp ngụy trang. Phải lớn hơn mọi colorId hợp lệ trong
        // ColorConfigDb để hai dải không bao giờ chồng lên nhau.
        public const int CamouflageMatchOffset = 1000;
        
        public int ColorMatchId
        {
            get
            {
                int color = ColorId;
                if (color < 0) return color;
                return CamouflageMoverModifier.IsCamouflagedMover(this) ? CamouflageMatchOffset + color : color;
            }
        }

        // Màu gốc của ball. Camouflage thay hẳn màu này khi được lột, nên phải hỏi modifier trước khi
        // đọc Data.colorId — Data là LevelData đang nằm trong cache, không được sửa.
        public int TrueColorId
        {
            get
            {
                foreach (var mod in _modifiers)
                {
                    if (mod is IRevealColorMoverModifier { HasRevealedColor: true } reveal)
                        return reveal.RevealedColorId;
                }
                return Data.colorId;
            }
        }

        public IColorMaskMoverModifier OutermostActiveMask()
        {
            IColorMaskMoverModifier outermost = null;
            foreach (var mod in _modifiers)
            {
                if (mod is not IColorMaskMoverModifier mask || !mask.IsMaskActive) continue;
                // >= : hai lớp cùng cấp thì cái đứng sau trong list được coi là ngoài hơn, để kết quả
                // vẫn xác định thay vì phụ thuộc thứ tự duyệt.
                if (outermost == null || mask.MaskLayer >= outermost.MaskLayer) outermost = mask;
            }
            return outermost;
        }

        public bool IsOutermostMask(IColorMaskMoverModifier mask)
        {
            return mask != null && ReferenceEquals(OutermostActiveMask(), mask);
        }
        
        public bool IsMaskedBehindOuterLayer(IMoverModifier modifier)
        {
            var mask = OutermostActiveMask();
            return mask != null && !ReferenceEquals(mask, modifier);
        }

        public void NotifyOuterMaskRemoved()
        {
            foreach (var mod in _modifiers)
            {
                if (mod is IColorMaskMoverModifier mask) mask.OnOuterMaskRemoved();
            }
        }

        public Mover(MoverData data, IGameStatusService statusService)
        {
            Data = data;
            _gameStatusService = statusService;
        }

        // Bắn sau khi modifier đã Initialize: MoverView dựa vào đây để gắn view modifier cho những
        // mechanic được thêm SAU lúc Bind (ví dụ Hidden/Star xuất hiện khi camo được lột).
        public event Action<IMoverModifier> OnModifierAdded;

        public void AddModifier(IMoverModifier modifier)
        {
            if (modifier == null) return;

            _modifiers.Add(modifier);
            modifier.Initialize(this);
            OnModifierAdded?.Invoke(modifier);
        }

        public void NotifyStateChanged()
        {
            OnStateChanged?.Invoke();
        }

        public void SetClickable(bool clickable)
        {
            _canClick = clickable;
            OnClickableChanged?.Invoke(CanClick);
        }

        public void Dispose()
        {
            foreach (var mod in _modifiers)
            {
                mod.Dispose();
            }
            _modifiers.Clear();
        }
        
        public void HandleMoverClicked()
        {
            if (_gameStatusService == null  || _gameStatusService.CurrentStatus != GameStatus.InGame)
            {
                return;                
            }
            OnClicked?.Invoke(this);
        }
    }
}