using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace YouTubeLinkParser
{
    internal class Parsers
    {
        internal static string? GetChannelId(UrlRoute route, IReadOnlyList<string> pathComponents,
            NameValueCollection queryString, bool isShortUrl, string fragment)
        {
            string? channelId = null;
            switch (route)
            {
                case UrlRoute.Channel:
                {
                    if (pathComponents.Count >= 2) channelId = pathComponents[1];
                    break;
                }

                case UrlRoute.Attribution:
                {
                    var target = queryString.Get("u");
                    if (!string.IsNullOrWhiteSpace(target))
                    {
                        channelId = target.Split("/channel/").LastOrDefault() ?? string.Empty;
                        if (channelId.StartsWith("/watch?v=") || channelId.StartsWith("/v/")) channelId = string.Empty;
                    }

                    break;
                }

                case UrlRoute.Root:
                case UrlRoute.Other:
                case UrlRoute.UserAlias:
                {
                    if (!isShortUrl && pathComponents.Count >= 1 && !string.IsNullOrWhiteSpace(pathComponents[0]))
                        channelId = pathComponents[0];
                    else if (Regex.IsMatch(fragment, @"#/channel/([a-zA-Z0-9])"))
                        channelId = fragment.Split(@"#/channel/").LastOrDefault()?.Split("?").FirstOrDefault()
                            ?.Split("&").FirstOrDefault();
                    else if (Regex.IsMatch(fragment, @"#!/([a-zA-Z0-9])"))
                        channelId = fragment.Split(@"#!/").LastOrDefault()?.Split("?").FirstOrDefault()?.Split("&")
                            .FirstOrDefault();

                    break;
                }

                default:
                    return null;
            }

            channelId = HttpUtility.UrlDecode(channelId ?? string.Empty);
            channelId = channelId.Split("?").FirstOrDefault() ?? string.Empty;

            channelId = channelId.Split("http://").FirstOrDefault() ?? string.Empty;
            channelId = channelId.Split("https://").FirstOrDefault() ?? string.Empty;

            return Regex.IsMatch(HttpUtility.UrlEncode(Services.RemoveDiacritics(channelId)), @"[a-zA-Z0-9\-_\%\+]{1,}")
                ? channelId
                : null;
        }

        internal static string? GetUserId(UrlRoute route, IReadOnlyList<string> pathComponents,
            NameValueCollection queryString, string fragment)
        {
            string? username = string.Empty;
            switch (route)
            {
                case UrlRoute.User:
                case UrlRoute.UserAlias:
                {
                    if (pathComponents.Count >= 2) username = HttpUtility.UrlDecode(pathComponents[1]);

                    break;
                }

                case UrlRoute.Profile:
                {
                    var user = queryString.Get("user");
                    if (!string.IsNullOrWhiteSpace(user)) username = user;

                    break;
                }

                case UrlRoute.Subscription:
                {
                    username = queryString.Get("add_user");
                    break;
                }

                default:
                {
                    if (!Regex.IsMatch(fragment, @"#/user/([a-zA-Z0-9])")) return null;
                    username = fragment.Split(@"#/user/").LastOrDefault()?.Split("?").FirstOrDefault()?.Split("&")
                        .FirstOrDefault() ?? string.Empty;
                    break;
                }
            }

            if (username == null) return null;
            if (username.Contains(":") && !username.Contains("http:") && !username.Contains("https:"))
                return null;

            username = username.Split("http://").FirstOrDefault() ?? string.Empty;
            username = username.Split("http:").FirstOrDefault() ?? string.Empty;

            username = username.Split("https://").FirstOrDefault() ?? string.Empty;
            username = username.Split("https:").FirstOrDefault() ?? string.Empty;
            return username;
        }

        internal static string? GetPlaylistId(NameValueCollection queryString, string fragment)
        {
            if (!string.IsNullOrWhiteSpace(queryString.Get("p")))
            {
                return queryString.Get("p");
            }
            
            if (string.IsNullOrWhiteSpace(queryString.Get("list")))
            {
                if (!fragment.StartsWith("#")) return null;

                fragment = fragment.Substring(1, fragment.Length - 1);
                var fragmentParsed = HttpUtility.ParseQueryString(fragment);
                if (!string.IsNullOrWhiteSpace(fragmentParsed.Get("list"))) return fragmentParsed.Get("list");
                if (!string.IsNullOrWhiteSpace(fragmentParsed.Get("/watch?list")))
                    return fragmentParsed.Get("/watch?list");
            }
            else
            {
                return queryString.Get("list");
            }

            return null;
        }

        internal static string? GetSearchResults(NameValueCollection queryString, string fragment)
        {
            if (!string.IsNullOrWhiteSpace(queryString.Get("search_query")))
            {
                return queryString.Get("search_query");
            }
            
            if (!string.IsNullOrWhiteSpace(queryString.Get("q")))
            {
                return queryString.Get("q");
            }

            return null;
        }

        internal static string? GetVideoId(UrlRoute route, IReadOnlyList<string> pathComponents,
            NameValueCollection queryString, bool isShortUrl, string fragment)
        {
            string? videoId = null;
            switch (route)
            {
                case UrlRoute.Watch:
                {
                    if (!string.IsNullOrWhiteSpace(queryString.Get("v")))
                        videoId = queryString.Get("v");
                    else if (!string.IsNullOrWhiteSpace(queryString.Get("vi")))
                        videoId = queryString.Get("vi");
                    else if (!string.IsNullOrWhiteSpace(queryString.Get("video_src")))
                        videoId = queryString.Get("video_src");
                    else if (!string.IsNullOrWhiteSpace(queryString.Get("src_vid")))
                        videoId = queryString.Get("src_vid");
                    else if (pathComponents.Count >= 2 && !string.IsNullOrWhiteSpace(pathComponents[1]))
                        videoId = pathComponents[1];

                    break;
                }
                case UrlRoute.Video:
                {
                    if (pathComponents.Count >= 2 && !string.IsNullOrWhiteSpace(pathComponents[1]))
                        videoId = pathComponents[1].Split("&").FirstOrDefault() ?? string.Empty;

                    break;
                }

                case UrlRoute.Embed:
                {
                    if (pathComponents.Count >= 2 && !string.IsNullOrWhiteSpace(pathComponents[1]))
                    {
                        if (pathComponents[1] != "watch")
                        {
                            videoId = HttpUtility.UrlDecode(pathComponents[1]);

                            if (videoId.Contains("?")) videoId = videoId.Split("?").First();
                        }
                        else
                        {
                            videoId = queryString.Get("v");
                        }
                    }

                    break;
                }

                case UrlRoute.Attribution:
                {
                    var target = queryString.Get("u");
                    if (!string.IsNullOrWhiteSpace(target))
                    {
                        videoId = HttpUtility.ParseQueryString(target.Split("?").LastOrDefault() ?? string.Empty).Get("v");
                    }
                    else if (Regex.IsMatch(queryString.ToString() ?? string.Empty, @"\/watch\?v=[a-zA-Z0-9_-]{8,14}$"))
                    {
                        videoId = queryString.ToString()?.Split("v=").LastOrDefault();
                    }

                    break;
                }

                case UrlRoute.Root:
                {
                    if (!string.IsNullOrWhiteSpace(queryString.Get("v")))
                    {
                        videoId = queryString.Get("v");
                    }
                    else if (!string.IsNullOrWhiteSpace(queryString.Get("vi")))
                    {
                        videoId = queryString.Get("vi");
                    }
                    else
                    {
                        if (fragment.StartsWith("#"))
                        {
                            fragment = fragment.Substring(1, fragment.Length - 1);
                            var fragmentParsed = HttpUtility.ParseQueryString(fragment);
                            if (!string.IsNullOrWhiteSpace(fragmentParsed.Get("v")))
                                videoId = fragmentParsed.Get("v");
                            else if (!string.IsNullOrWhiteSpace(fragmentParsed.Get("/watch?v")))
                                videoId = fragmentParsed.Get("/watch?v");
                        }
                    }

                    break;
                }

                default:
                {
                    if (isShortUrl && pathComponents.Count >= 1 && !string.IsNullOrWhiteSpace(pathComponents[0]))
                        videoId = pathComponents[0].Split("&").FirstOrDefault();
                    else if (Regex.IsMatch(fragment, @"#/watch\?v=([a-zA-Z0-9\:\/\/]{8,})"))
                        videoId = fragment.Split(@"#/watch?v=").LastOrDefault();

                    break;
                }
            }


            if (videoId == null)
            {
                if (!fragment.StartsWith("#p/a/u/") && !fragment.StartsWith("#p/u/")) return videoId;

                var fragmentVideoId = fragment.Split(@"/").LastOrDefault();
                fragmentVideoId = fragmentVideoId?.Split("?").FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(fragmentVideoId)) videoId = fragmentVideoId;
            }

            return CleanVideoId(videoId);
        }

        private static string? CleanVideoId(string? videoId)
        {
            // if the video ID contains a URL-encoded slash (or a regular slash) YouTube will just parse the first part
            videoId = HttpUtility.UrlDecode(videoId);

            if (videoId == null) return null;

            videoId = videoId.Split("http://").FirstOrDefault() ?? string.Empty;
            videoId = videoId.Split("https://").FirstOrDefault() ?? string.Empty;

            videoId = videoId.Split("?").FirstOrDefault() ?? string.Empty;

            if (videoId.Contains("/")) videoId = videoId.Split("/").First();

            // YouTube will remove all characters after a video id until it matches one in its database. This is a crude approximation because
            // it is impossible to match exactly as we'd need to know every video in YouTube's database.
            videoId = Regex.Split(videoId ?? string.Empty,
                    "[^a-zA-Z0-9_-]")
                .FirstOrDefault() ?? string.Empty;

            return !Regex.IsMatch(videoId,
                @"^[a-zA-Z0-9_-]{8,}$")
                ? null
                : videoId;
        }
    }
}