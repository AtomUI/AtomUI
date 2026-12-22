<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:l="urn:oasis:names:tc:xliff:document:2.0">
    <xsl:output method="text" encoding="UTF-8" />
    <xsl:template match="/l:xliff">
        <xsl:variable name="type" select="substring-after(l:file/@id,'AtomUIGallery.Localization.')" />
        <xsl:variable name="culture">
            <xsl:choose>
                <xsl:when test="@trgLang"><xsl:value-of select="@trgLang" /></xsl:when>
                <xsl:otherwise><xsl:value-of select="@srcLang" /></xsl:otherwise>
            </xsl:choose>
        </xsl:variable>
        <xsl:text>// &lt;auto-generated /&gt;
using Avalonia.Controls;
using AtomUIGallery.Localization;

namespace AtomUIGallery.Workspace.Views;

internal static partial class GuideLanguage
{
    internal static void </xsl:text>
        <xsl:value-of select="substring-before($type,'LangResourceKind')" />
        <xsl:value-of select="translate($culture,'-','_')" />
        <xsl:text>(ResourceDictionary resources)
    {
</xsl:text>
        <xsl:for-each select="l:file/l:unit">
            <xsl:if test="$type != 'CaseNavigationLangResourceKind' or contains('|Overview|Community|Components|ExploreComponents|TrySample|ExploreSample|ExploreCommunity|Channels|ReportIssue|Installation|BannerDescription|',concat('|',@id,'|'))">
                <xsl:text>        resources[</xsl:text><xsl:value-of select="$type" />.<xsl:value-of select="@id" /><xsl:text>] = """</xsl:text>
                <xsl:value-of select="l:segment/l:target | l:segment[not(l:target)]/l:source" />
                <xsl:text>""";
</xsl:text>
            </xsl:if>
        </xsl:for-each>
        <xsl:text>    }
}
</xsl:text>
    </xsl:template>
</xsl:stylesheet>
