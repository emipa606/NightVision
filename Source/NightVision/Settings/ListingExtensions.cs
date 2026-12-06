using UnityEngine;
using Verse;

namespace NightVision;

public static class ListingExtensions
{
    extension(Listing_Standard listing)
    {
        public Listing_Standard SubListing(float height, float contract = 48f)
        {
            var subRect = listing.GetRect(height);
            Widgets.DrawMenuSection(subRect);
            subRect.xMin += contract / 2;
            subRect.xMax -= contract / 2;
            var result = new Listing_Standard();
            result.Begin(subRect);

            return result;
        }

        public void ShortGapLine(float gapHeight = 12f)
        {
            var rect = listing.GetRect(gapHeight);
            var x = rect.x + 30f;
            var y = rect.y + (gapHeight / 2f);
            var color = GUI.color;
            GUI.color = color * new Color(1f, 1f, 1f, 0.4f);
            Widgets.DrawLineHorizontal(x, y, listing.ColumnWidth - 60f);
            GUI.color = color;
        }
    }
}