using System;
using System.Collections.Generic;

namespace YouTubeLinkParser
{
    internal enum UrlRoute
    {
        Root,
        Other,
        Channel,
        User,
        UserAlias,
        Profile,
        Subscription,
        Watch,
        Video,
        Embed,
        Attribution,
        Reserved,
    }

    internal static class UrlRoutes
    {
        private static readonly Dictionary<string, UrlRoute> ByFirstSegment = new(StringComparer.Ordinal)
        {
            ["c"] = UrlRoute.Channel,
            ["channel"] = UrlRoute.Channel,
            ["feed"] = UrlRoute.Channel,
            ["user"] = UrlRoute.User,
            // Unlike /user/, these paths also allow a custom channel match.
            ["u"] = UrlRoute.UserAlias,
            ["addme"] = UrlRoute.UserAlias,
            ["profile"] = UrlRoute.Profile,
            ["subscription_center"] = UrlRoute.Subscription,
            ["watch"] = UrlRoute.Watch,
            ["watch_popup"] = UrlRoute.Watch,
            ["ytscreeningroom"] = UrlRoute.Watch,
            ["v"] = UrlRoute.Video,
            ["vi"] = UrlRoute.Video,
            ["e"] = UrlRoute.Video,
            ["embed"] = UrlRoute.Embed,
            ["attribution_link"] = UrlRoute.Attribution,

            // These pages must not be interpreted as custom channel names.
            ["about"] = UrlRoute.Reserved,
            ["ads"] = UrlRoute.Reserved,
            ["comment"] = UrlRoute.Reserved,
            ["creatorresearch"] = UrlRoute.Reserved,
            ["creators"] = UrlRoute.Reserved,
            ["creators-for-change"] = UrlRoute.Reserved,
            ["csai-match"] = UrlRoute.Reserved,
            ["get_video"] = UrlRoute.Reserved,
            ["get_video_info"] = UrlRoute.Reserved,
            ["giftcards"] = UrlRoute.Reserved,
            ["goldenpass"] = UrlRoute.Reserved,
            ["howyoutubeworks"] = UrlRoute.Reserved,
            ["intl"] = UrlRoute.Reserved,
            ["jobs"] = UrlRoute.Reserved,
            ["kids"] = UrlRoute.Reserved,
            ["live_chat"] = UrlRoute.Reserved,
            ["login"] = UrlRoute.Reserved,
            ["measurementprogram"] = UrlRoute.Reserved,
            ["my_account"] = UrlRoute.Reserved,
            ["nextup"] = UrlRoute.Reserved,
            ["originals"] = UrlRoute.Reserved,
            ["playlist"] = UrlRoute.Reserved,
            ["results"] = UrlRoute.Reserved,
            ["signup"] = UrlRoute.Reserved,
            ["sitemaps"] = UrlRoute.Reserved,
            ["space"] = UrlRoute.Reserved,
            ["t"] = UrlRoute.Reserved,
            ["timedtext_video"] = UrlRoute.Reserved,
            ["trends"] = UrlRoute.Reserved,
            ["verify_age"] = UrlRoute.Reserved,
            ["watch_ajax"] = UrlRoute.Reserved,
            ["watch_fragments_ajax"] = UrlRoute.Reserved,
            ["watch_queue_ajax"] = UrlRoute.Reserved,
            ["yt"] = UrlRoute.Reserved,
        };

        internal static UrlRoute Match(IReadOnlyList<string> path)
        {
            return path.Count == 0
                ? UrlRoute.Root
                : ByFirstSegment.GetValueOrDefault(path[0], UrlRoute.Other);
        }
    }
}
