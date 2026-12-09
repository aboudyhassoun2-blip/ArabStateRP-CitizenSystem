# نظام شخصيات لعبة ArabState Rp

هذا النظام يسمح لك بإدارة شخصية مواطن مع ثلاثة أزياء:
- مواطن عادي (Civilian)
- جيش (Army)
- شرطة (Police)
- طبيب (Doctor)

## هيكل المجلدات

```
Assets/ArabStateRP/
├── Scripts/
│   ├── CitizenManager.cs
│   └── CitizenUI.cs
├── Prefabs/
│   └── Citizen.prefab
├── Materials/
│   ├── Civilian.mat
│   ├── Army.mat
│   ├── Police.mat
│   └── Doctor.mat
└── Models/
    ├── CitizenBase.fbx
    ├── ArmyUniform.fbx
    ├── PoliceUniform.fbx
    └── DoctorUniform.fbx
```

## خطوات الإعداد في Unity

### 1. جلب الشخصية الأساسية
اذهب إلى [Mixamo.com](https://www.mixamo.com) (مجاني مع حساب Adobe):
- اختر شخصية بشرية أساسية (Male/Female Citizen).
- حمّلها كـ **FBX** مع rigging ورسوم متحركة (Idle, Walk, Run).
- ضع الملف في `Assets/ArabStateRP/Models/CitizenBase.fbx`.

### 2. جلب أو تصميم الأزياء
- حمّل موديلات بدلات الجيش والشرطة والطبيب من Unity Asset Store أو صممها في Blender.
- ضع كل موديل في مجلد Models entsprechend.
- في مشهد Unity، أنشئ Empty GameObject لكل زي وضع موديل الزي بداخله.

### 3. إضافة السكربتات
- أضف ملف `CitizenManager.cs` على كائن الشخصية في المشهد.
- أضف ملف `CitizenUI.cs` على كانفاس الواجهة (Canvas).

### 4. الربط في Inspector
اسحب الأجزاء والمواد في الحقول المقابلة:

| الحقل | ما تسحبه |
|-------|----------|
| Base Body | جسم الشخصية الأساسي |
| Army Uniform | كائن بدلة الجيش |
| Police Uniform | كائن بدلة الشرطة |
| Doctor Uniform | كائن بدلة الطبيب |
| Civilian Material | مادة الزي المدني |
| Army Material | مادة الزي العسكري |
| Police Material | مادة زي الشرطة |
| Doctor Material | مادة زي الطبيب |
| Animator | مكون Animator للشخصية |

### 5. ربط أزرار الواجهة
اسحب أزرار UI الأربعة في حقول CitizenUI:
- btnCivilian → زر المواطن
- btnArmy → زر الجيش
- btnPolice → زر الشرطة
- btnDoctor → زر الطبيب

### 6. تشغيل اللعبة
اضغط Play وجرب تبديل الأزياء بالأزرار.

## ملاحظات هامة

- لا يمكنني إنشاء ملفات `.fbx` أو `.blend` مباشرة، يجب أن تجلبها من Mixamo أو تنشئها في Blender.
- السكربتات جاهزة للاستخدام الفوري بمجرد ربط الأجزاء في Inspector.
- يمكنك توسيع النظام بإضافة زيول جديدة عبر إضافة قيم جديدة لـ `UniformType` وتعديل دالة `SetUniform`.

## المطور
Baraa Agent — للتواصل: @aboudy2312