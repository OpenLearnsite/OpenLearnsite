using System;
using System.Data;

namespace LearnSite.BLL
{
    public class ScoreConfig
    {
        private readonly LearnSite.DAL.ScoreConfig dal = new LearnSite.DAL.ScoreConfig();

        public ScoreConfig()
        { }

        public bool Exists(int SCid)
        {
            return dal.Exists(SCid);
        }

        public int Add(LearnSite.Model.ScoreWeightConfig model)
        {
            return dal.Add(model);
        }

        public void Update(LearnSite.Model.ScoreWeightConfig model)
        {
            dal.Update(model);
        }

        public void Delete(int SCid)
        {
            dal.Delete(SCid);
        }

        public LearnSite.Model.ScoreWeightConfig GetModel(int SCid)
        {
            return dal.GetModel(SCid);
        }

        public LearnSite.Model.ScoreWeightConfig GetDefaultConfig()
        {
            return dal.GetDefaultConfig();
        }

        public DataSet GetList(string strWhere)
        {
            return dal.GetList(strWhere);
        }

        public DataSet GetList(int Top, string strWhere, string filedOrder)
        {
            return dal.GetList(strWhere);
        }

        public int GetRecordCount(string strWhere)
        {
            return dal.GetRecordCount(strWhere);
        }

        public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
        {
            return dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
        }

        public LearnSite.Model.ScoreWeightConfig GetCurrentConfig()
        {
            LearnSite.Model.ScoreWeightConfig config = GetDefaultConfig();
            if (config == null)
            {
                config = new LearnSite.Model.ScoreWeightConfig();
                config.SCname = "默认配置";
                config.AttitudeWeight = 0.3m;
                config.WorkWeight = 0.4m;
                config.ExamWeight = 0.2m;
                config.SignInWeight = 0.1m;
                config.CalculateType = "cumulative";
                config.SCreatetime = DateTime.Now;
                config.SUpdatetime = DateTime.Now;
                int id = Add(config);
                config.SCid = id;
            }
            if (string.IsNullOrEmpty(config.CalculateType))
            {
                config.CalculateType = "cumulative";
            }
            return config;
        }

        public bool SaveConfig(LearnSite.Model.ScoreWeightConfig model)
        {
            try
            {
                if (Exists(model.SCid))
                {
                    model.SUpdatetime = DateTime.Now;
                    Update(model);
                }
                else
                {
                    model.SCreatetime = DateTime.Now;
                    model.SUpdatetime = DateTime.Now;
                    Add(model);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ResetToDefault()
        {
            try
            {
                LearnSite.Model.ScoreWeightConfig config = GetDefaultConfig();
                if (config != null)
                {
                    config.SCname = "默认配置";
                    config.AttitudeWeight = 0.3m;
                    config.WorkWeight = 0.4m;
                    config.ExamWeight = 0.2m;
                    config.SignInWeight = 0.1m;
                    config.CalculateType = "cumulative";
                    config.SUpdatetime = DateTime.Now;
                    Update(config);
                }
                else
                {
                    config = new LearnSite.Model.ScoreWeightConfig();
                    config.SCname = "默认配置";
                    config.AttitudeWeight = 0.3m;
                    config.WorkWeight = 0.4m;
                    config.ExamWeight = 0.2m;
                    config.SignInWeight = 0.1m;
                    config.CalculateType = "cumulative";
                    config.SCreatetime = DateTime.Now;
                    config.SUpdatetime = DateTime.Now;
                    Add(config);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}