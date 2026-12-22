// This code is auto generated. Do not modify.
// Copyright (c) Qinware Technologies Co., Ltd. 2019-2025. All rights reserved.
// Copyright (c) Ant Design Authors 2025 https://github.com/ant-design/ant-design
#nullable enable

using Avalonia;
using System;
using Avalonia.Media;
using AtomUI.Controls;
using AtomUI.Media;
namespace AtomUI.Icons.AntDesign;

public class TwitchOutlined : AntDesignIcon
{
    public TwitchOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 1024, 1024);
    }

    public override Icon CreateInstance()
    {
        return new TwitchOutlined();
    }

    private static readonly DrawingInstruction[] StaticInstructions = [
        new PathDrawingInstruction()
        {
            Data = StreamGeometry.Parse("M52.133 0 0 139.167v556.466h191.2V800h104.4l104.233-104.4h156.5L765 487V0zm69.534 69.5H695.5v382.633L573.767 573.867H382.5L278.267 678.1V573.867h-156.6zM313 417.4h69.5V208.733H313zm191.167 0H573.7V208.733h-69.533z"),
            FillBrush = IconBrushType.Stroke,
            Transform = TransformParser.Parse("translate(114 112)").Value
        }
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

