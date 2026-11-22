<%@ WebHandler Language="C#" Class="typingSave" %>

using System;
using System.Web;
using Newtonsoft.Json;

public class typingSave : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.ContentEncoding = System.Text.Encoding.UTF8;
        context.Response.Charset = "utf-8";

        string id = context.Request.Form["id"];
        if (String.IsNullOrEmpty(id))
        {
            id = context.Request.QueryString["id"];
        }

        int totalChars = ReadInt(context, "totalChars");
        int typedChars = ReadInt(context, "typedChars");
        int correctChars = ReadInt(context, "correctChars");
        int wrongChars = ReadInt(context, "wrongChars");
        int seconds = ReadInt(context, "seconds");

        LearnSite.Common.TypingActivityConfig config = LoadConfig(id);

        LearnSite.BLL.TypingSubmitResult result;
        try
        {
            result = LearnSite.BLL.TypingActivity.Submit(id, config, totalChars, typedChars, correctChars, wrongChars, seconds);
        }
        catch (Exception ex)
        {
            LearnSite.Common.Log.Addlog("打字活动提交异常", ex.StackTrace);
            result = new LearnSite.BLL.TypingSubmitResult();
            result.Success = false;
            result.Message = "提交失败：" + ex.Message;
        }

        context.Response.Write(JsonConvert.SerializeObject(new
        {
            success = result.Success,
            message = result.Message,
            score = result.Score,
            credit = result.CreditScore,
            locked = result.ScoreLocked,
            speed = result.Speed,
            accuracy = result.Accuracy,
            completion = result.Completion,
            totalChars = result.TotalChars,
            typedChars = result.TypedChars,
            correctChars = result.CorrectChars,
            wrongChars = result.WrongChars,
            seconds = result.Seconds,
            passed = result.Passed,
            scored = result.Scored,
            rankSynced = result.RankSynced,
            rankMessage = result.RankMessage
        }));
    }

    /// <summary>配置以服务端 Mission.Mcase 为准，避免前端伪造规则</summary>
    private static LearnSite.Common.TypingActivityConfig LoadConfig(string id)
    {
        LearnSite.Common.TypingActivityConfig config = LearnSite.Common.TypingActivityConfig.CreateDefault();
        if (String.IsNullOrEmpty(id))
        {
            return config;
        }

        string[] parts = id.Split('-');
        if (parts.Length < 2)
        {
            return config;
        }

        int mid;
        if (!Int32.TryParse(parts[1].Trim(), out mid) || mid <= 0)
        {
            return config;
        }

        try
        {
            LearnSite.BLL.Mission mbll = new LearnSite.BLL.Mission();
            LearnSite.Model.Mission model = mbll.GetModel(mid);
            if (model != null)
            {
                config = LearnSite.Common.TypingActivityConfig.Parse(model.Mcase);
            }
        }
        catch
        {
            config = LearnSite.Common.TypingActivityConfig.CreateDefault();
        }

        return config;
    }

    private static int ReadInt(HttpContext context, string key)
    {
        string value = context.Request.Form[key];
        if (String.IsNullOrEmpty(value))
        {
            value = context.Request.QueryString[key];
        }

        int result;
        if (Int32.TryParse(value, out result))
        {
            return result;
        }
        return 0;
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}
