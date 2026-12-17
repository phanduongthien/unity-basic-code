using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BtnSettingToogle : ButtonAbstract
{
    // Phim tat Esc da chuyen sang UISetting.HotkeyToogleSetting(),
    // nut nay chi con lo viec bam chuot.
    protected override void OnClick()
    {
        UISetting.Instance.Toggle();
    }
}
