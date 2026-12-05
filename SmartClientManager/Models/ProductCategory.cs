using System;
using System.Collections.Generic;

namespace SmartClientManager.Models
{
    /// <summary>
    /// Represents the five supported product categories for client registration.
    /// </summary>
    public enum ProductCategory
    {
        Software = 0,
        LaptopsAndPC = 1,
        Games = 2,
        OfficeTools = 3,
        Accessories = 4
    }

    /// <summary>
    /// Provides display-name conversion and parsing helpers for <see cref="ProductCategory"/>.
    /// </summary>
    public static class ProductCategoryExtensions
    {
        private static readonly Dictionary<ProductCategory, string> DisplayNames = new()
        {
            { ProductCategory.Software, "Software" },
            { ProductCategory.LaptopsAndPC, "Laptops & PC" },
            { ProductCategory.Games, "Games" },
            { ProductCategory.OfficeTools, "Office Tools" },
            { ProductCategory.Accessories, "Accessories" }
        };

        /// <summary>
        /// Returns the user-friendly display label for a category.
        /// </summary>
        public static string ToDisplayName(this ProductCategory category)
        {
            return DisplayNames.TryGetValue(category, out string? label)
                ? label
                : category.ToString();
        }

        /// <summary>
        /// Parses either a display label (e.g., "Laptops &amp; PC") or enum name into a <see cref="ProductCategory"/>.
        /// </summary>
        public static bool TryParseCategory(string? value, out ProductCategory category)
        {
            category = ProductCategory.Software;
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string normalized = value.Trim();
            foreach (var pair in DisplayNames)
            {
                if (string.Equals(pair.Value, normalized, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(pair.Key.ToString(), normalized, StringComparison.OrdinalIgnoreCase))
                {
                    category = pair.Key;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns all categories with their display names for binding UI controls.
        /// </summary>
        public static IReadOnlyList<KeyValuePair<ProductCategory, string>> GetAllDisplayItems()
        {
            return new List<KeyValuePair<ProductCategory, string>>(DisplayNames);
        }
    }
}
