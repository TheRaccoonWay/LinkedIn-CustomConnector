using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class Script : ScriptBase
{
    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        try
        {
            if (this.Context.OperationId == "CreatePostSimple")
            {
                return await this.HandleCreatePostSimple().ConfigureAwait(false);
            }

            return await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            var errorResponse = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent(
                    JsonConvert.SerializeObject(new { error = "Connector error", message = ex.Message }),
                    Encoding.UTF8,
                    "application/json"
                )
            };
            return errorResponse;
        }
    }

    private async Task<HttpResponseMessage> HandleCreatePostSimple()
    {
        // Query-Parameter auslesen
        var query = HttpUtility.ParseQueryString(this.Context.Request.RequestUri.Query);
        var personId = query.Get("personId");
        var postText = query.Get("postText");
        var articleUrl = query.Get("articleUrl");
        var articleTitle = query.Get("articleTitle");
        var articleDescription = query.Get("articleDescription");
        var thumbnailUrl = query.Get("thumbnailUrl");
        var visibility = query.Get("visibility") ?? "PUBLIC";
        var lifecycleState = query.Get("lifecycleState") ?? "PUBLISHED";

        // Input-Validierung
        if (string.IsNullOrWhiteSpace(personId))
            return CreateErrorResponse(HttpStatusCode.BadRequest, "Person ID is required");

        if (string.IsNullOrWhiteSpace(postText))
            return CreateErrorResponse(HttpStatusCode.BadRequest, "Post text is required");

        if (!System.Text.RegularExpressions.Regex.IsMatch(personId, @"^[a-zA-Z0-9\-_]+$"))
            return CreateErrorResponse(HttpStatusCode.BadRequest, "Invalid Person ID format");

        if (postText.Length > 3000)
            return CreateErrorResponse(HttpStatusCode.BadRequest, "Post text exceeds 3000 character limit");

        if (visibility != "PUBLIC" && visibility != "CONNECTIONS")
            return CreateErrorResponse(HttpStatusCode.BadRequest, "Visibility must be PUBLIC or CONNECTIONS");

        if (lifecycleState != "PUBLISHED" && lifecycleState != "DRAFT")
            return CreateErrorResponse(HttpStatusCode.BadRequest, "Lifecycle state must be PUBLISHED or DRAFT");

        // ShareContent aufbauen
        var shareContent = new JObject
        {
            ["shareCommentary"] = new JObject
            {
                ["text"] = postText
            }
        };

        // Artikel-Link einbauen falls vorhanden
        if (!string.IsNullOrWhiteSpace(articleUrl))
        {
            shareContent["shareMediaCategory"] = "ARTICLE";

            var mediaItem = new JObject
            {
                ["status"] = "READY",
                ["originalUrl"] = articleUrl,
                ["title"] = new JObject { ["text"] = articleTitle ?? "" },
                ["description"] = new JObject { ["text"] = articleDescription ?? "" }
            };

            // Thumbnail einbauen falls vorhanden
            if (!string.IsNullOrWhiteSpace(thumbnailUrl))
            {
                mediaItem["thumbnails"] = new JArray
                {
                    new JObject { ["url"] = thumbnailUrl }
                };
            }

            shareContent["media"] = new JArray { mediaItem };
        }
        else
        {
            shareContent["shareMediaCategory"] = "NONE";
        }

        // Vollständigen Request-Body aufbauen
        var requestBody = new JObject
        {
            ["author"] = $"urn:li:person:{personId}",
            ["lifecycleState"] = lifecycleState,
            ["specificContent"] = new JObject
            {
                ["com.linkedin.ugc.ShareContent"] = shareContent
            },
            ["visibility"] = new JObject
            {
                ["com.linkedin.ugc.MemberNetworkVisibility"] = visibility
            }
        };

        var jsonBody = requestBody.ToString(Newtonsoft.Json.Formatting.None);

        // Request URI anpassen
        var originalUri = this.Context.Request.RequestUri.ToString();
        var baseUri = originalUri.Split('?')[0].Replace("/simple", "");

        try
        {
            this.Context.Request.RequestUri = new Uri(baseUri);
        }
        catch (UriFormatException)
        {
            return CreateErrorResponse(HttpStatusCode.InternalServerError, "Invalid URI format");
        }

        this.Context.Request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await this.Context.SendAsync(this.Context.Request, this.CancellationToken).ConfigureAwait(false);
        }
        catch (TaskCanceledException)
        {
            return CreateErrorResponse(HttpStatusCode.RequestTimeout, "Request timed out");
        }
        catch (HttpRequestException ex)
        {
            return CreateErrorResponse(HttpStatusCode.BadGateway, $"LinkedIn API error: {ex.Message}");
        }

        return response;
    }

    private HttpResponseMessage CreateErrorResponse(HttpStatusCode statusCode, string message)
    {
        var errorObject = new JObject
        {
            ["error"] = true,
            ["message"] = message,
            ["status"] = (int)statusCode
        };

        return new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(
                errorObject.ToString(Newtonsoft.Json.Formatting.None),
                Encoding.UTF8,
                "application/json"
            )
        };
    }
}
