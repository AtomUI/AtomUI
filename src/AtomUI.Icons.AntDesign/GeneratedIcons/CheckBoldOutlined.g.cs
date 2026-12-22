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

public class CheckBoldOutlined : AntDesignIcon
{
    public CheckBoldOutlined()
    {
        IconTheme = IconThemeType.Outlined;
        ViewBox = new Rect(0, 0, 1024, 1024);
    }

    public override Icon CreateInstance()
    {
        return new CheckBoldOutlined();
    }

    private static readonly DrawingInstruction[] StaticInstructions = [
        new PathDrawingInstruction()
        {
            Data = StreamGeometry.Parse("M1014.4 233.2l-84.6-84.6c-6-6-15.8-6-21.8 0L383.6 673.2 115.8 405.4c-6-6-15.8-6-21.8 0L9.6 490c-6 6-6 15.8 0 21.8l362.6 362.6c8.6 7.2 14.6 7.2 22.8 0l619.4-619.4C1020.4 249 1020.4 239.2 1014.4 233.2z"),
            FillBrush = IconBrushType.Stroke,
        }
    ];

    protected override IList<DrawingInstruction> DrawingInstructions => StaticInstructions;
}

