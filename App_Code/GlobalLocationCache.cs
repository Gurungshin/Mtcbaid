using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for GlobalLocationCache
/// </summary>
public static class GlobalLocationCache
{
    // Keys for caching
    private const string GeneralCacheKey = "General";
    // Method to load states into cache
    public static DataTable LoadGeneral()
    {
        if (HttpContext.Current.Cache[GeneralCacheKey] == null)
        {
            DataTable GenData = tableData.gendata();
            HttpContext.Current.Cache.Insert(GeneralCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[GeneralCacheKey];
    }
    // Method to clear state cache
    public static void ClearGeneralCache()
    {
        HttpContext.Current.Cache.Remove(GeneralCacheKey);
    }
    private const string CompleteWorkCacheKey = "CompleteWork";
    // Method to load states into cache
    public static DataTable LoadCompleteWork()
    {
        if (HttpContext.Current.Cache[CompleteWorkCacheKey] == null)
        {
            DataTable category = tableData.GetData("SELECT * FROM [Config].[WorkByyears]");
            HttpContext.Current.Cache.Insert(CompleteWorkCacheKey, category, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[CompleteWorkCacheKey];
    }


    public static void ClearCompleteWork()
    {
        HttpContext.Current.Cache.Remove(CompleteWorkCacheKey);
    }

    private const string WebCompleteWork = "WebCompleteWork";
    // Method to load states into cache
    public static DataTable LoadWebCompleteWork()
    {
        if (HttpContext.Current.Cache[WebCompleteWork] == null)
        {
            DataTable category = tableData.GetData("SELECT * FROM [Config].[WorkByyears] where isactive='True'");
            HttpContext.Current.Cache.Insert(WebCompleteWork, category, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[WebCompleteWork];
    }
    // Keys for caching
    private const string CategoryCacheKey = "Category";
    // Method to load states into cache
    public static DataTable LoadCategory()
    {
        if (HttpContext.Current.Cache[CategoryCacheKey] == null)
        {
            DataTable category = tableData.GetData("SELECT * FROM [Config].[Category]");
            HttpContext.Current.Cache.Insert(CategoryCacheKey, category, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[CategoryCacheKey];
    }


    public static void ClearCategoryCache()
    {
        HttpContext.Current.Cache.Remove(CategoryCacheKey);
    }

    private const string WebCategoryCacheKey = "WebCategory";
    // Method to load states into cache
    public static DataTable LoadCategoryWeb()
    {
        if (HttpContext.Current.Cache[WebCategoryCacheKey] == null)
        {
            DataTable category = tableData.GetData("SELECT * FROM [Config].[Category] where isactive='True'");
            HttpContext.Current.Cache.Insert(WebCategoryCacheKey, category, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[WebCategoryCacheKey];
    }
    // Keys for caching
    private const string ProjectCacheKey = "Project";
    // Method to load states into cache
    public static DataTable LoadProject()
    {
        if (HttpContext.Current.Cache[ProjectCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[Project]");
            HttpContext.Current.Cache.Insert(ProjectCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[ProjectCacheKey];
    }
    public static void ClearProjectCache()
    {
        HttpContext.Current.Cache.Remove(ProjectCacheKey);
    }
    // Keys for caching
    private const string ProjectCacheKeyWEB = "ProjectWEB";
    // Method to load states into cache
    public static DataTable LoadProjectWEB()
    {
        if (HttpContext.Current.Cache[ProjectCacheKeyWEB] == null)
        {
            DataTable GenData = tableData.GetData("SELECT ProjectImage,ProjectName,Alt,link,locations,CategoryID,isCompleted,isHome FROM [Config].[Project] where  isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(ProjectCacheKeyWEB, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[ProjectCacheKeyWEB];
    }
    // Keys for caching
    private const string BannerCacheKey = "Banner";
    // Method to load states into cache
    public static DataTable LoadBanner()
    {
        if (HttpContext.Current.Cache[BannerCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("select * from [Config].[Banner]");
            HttpContext.Current.Cache.Insert(BannerCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[BannerCacheKey];
    }

    // Keys for caching
    private const string BannerWebCacheKey = "BannerWeb";
    // Method to load states into cache
    public static DataTable LoadBannerWeb()
    {
        if (HttpContext.Current.Cache[BannerWebCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("select [BannerName]\r\n      ,[BannerImage]\r\n      ,[Alt]\r\n      ,[locations]\r\n    " +
                "  ,[NumIndex]\r\n      ,[d]\r\n      ,[sd]\r\n      ,[isHome] ,[CategoryID] from [Config].[Banner] where isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(BannerWebCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[BannerWebCacheKey];
    }
    public static void ClearBannerCache()
    {
        HttpContext.Current.Cache.Remove(BannerCacheKey);
    }
    // Keys for caching
    private const string GalleryCacheKey = "Gallery";
    // Method to load states into cache
    public static DataTable LoadGallery()
    {
        if (HttpContext.Current.Cache[GalleryCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[Gallery]");
            HttpContext.Current.Cache.Insert(GalleryCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[GalleryCacheKey];
    }
    // Keys for caching
    private const string GalleryCacheKeyWeb = "GalleryWeb";
    // Method to load states into cache
    public static DataTable LoadGalleryWeb()
    {
        if (HttpContext.Current.Cache[GalleryCacheKeyWeb] == null)
        {
            DataTable GenData = tableData.GetData("SELECT [GalleryName]\r\n      ,[GalleryImage]\r\n      ,[Alt]\r\n      ,[locations]\r\n" +
                "      ,[NumIndex]\r\n      ,[d]\r\n      ,[sd]\r\n      ,[isHome]\r\n      ,[isactive],[CategoryID] FROM [Config].[Gallery] where isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(GalleryCacheKeyWeb, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[GalleryCacheKeyWeb];
    }
    public static void ClearGalleryCache()
    {
        HttpContext.Current.Cache.Remove(GalleryCacheKey);
    }
    // Keys for caching
    private const string SliderCacheKey = "Slider";
    // Method to load states into cache
    public static DataTable LoadSlider()
    {
        if (HttpContext.Current.Cache[SliderCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[Slider]");
            HttpContext.Current.Cache.Insert(SliderCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[SliderCacheKey];
    }
    
    public static void ClearSliderCache()
    {
        HttpContext.Current.Cache.Remove(SliderCacheKey);
    }
    // Keys for caching
    private const string SliderCacheKey1 = "Slider1";
    public static DataTable LoadSlider1()
    {
        if (HttpContext.Current.Cache[SliderCacheKey1] == null)
        {
            DataTable GenData = tableData.GetData("SELECT SliderName,SliderImage,Alt FROM [Config].[Slider] where isactive='True' order By NumIndex");
            HttpContext.Current.Cache.Insert(SliderCacheKey1, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[SliderCacheKey1];
    }
    // Keys for caching
    private const string AwardCacheKey = "Award";
    // Method to load states into cache
    public static DataTable LoadAwards()
    {
        if (HttpContext.Current.Cache[AwardCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[Awards]");
            HttpContext.Current.Cache.Insert(AwardCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[AwardCacheKey];
    }
    public static void ClearAwardsCache()
    {
        HttpContext.Current.Cache.Remove(AwardCacheKey);
    }
    // Keys for caching
    private const string AwardWebCacheKey = "AwardWeb";
    // Method to load states into cache
    public static DataTable LoadWebAwards()
    {
        if (HttpContext.Current.Cache[AwardWebCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT AwardsName,AwardsImage,Alt FROM [Config].[Awards] where isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(AwardWebCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[AwardWebCacheKey];
    }
   
    // Keys for caching
    private const string MonthlyNewspaperCacheKey = "MonthlyNewspaper";
    // Method to load states into cache
    public static DataTable LoadMonthlyNewspaper()
    {
        if (HttpContext.Current.Cache[MonthlyNewspaperCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[MonthlyNewspaper]");
            HttpContext.Current.Cache.Insert(MonthlyNewspaperCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[MonthlyNewspaperCacheKey];
    }
    // Keys for caching
    private const string MonthlyNewspaperWebCacheKey = "MonthlyNewspaperWeb";
    // Method to load states into cache
    public static DataTable LoadWebMonthlyNewspaper()
    {
        if (HttpContext.Current.Cache[MonthlyNewspaperWebCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT MonthlyNewspaperName,MonthlyNewspaperImage,Alt FROM [Config].[MonthlyNewspaper] where isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(MonthlyNewspaperWebCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[MonthlyNewspaperWebCacheKey];
    }
    public static void ClearMonthlyNewspaperCache()
    {
        HttpContext.Current.Cache.Remove(MonthlyNewspaperWebCacheKey);
    }
    // Keys for caching
    private const string TestimonialCacheKey = "Testimonial";
    // Method to load states into cache
    public static DataTable LoadTestimonial()
    {
        if (HttpContext.Current.Cache[TestimonialCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[Testimonial]");
            HttpContext.Current.Cache.Insert(TestimonialCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[TestimonialCacheKey];
    }
    public static void ClearTestimonialCache()
    {
        HttpContext.Current.Cache.Remove(TestimonialCacheKey);
    }
    private const string TestimonialCacheKeyWeb = "TestimonialWeb";
    // Method to load states into cache
    public static DataTable LoadTestimonialWeb()
    {
        if (HttpContext.Current.Cache[TestimonialCacheKeyWeb] == null)
        {
            DataTable GenData = tableData.GetData("SELECT TestimonialName,TestimonialImage,star,Alt,NumIndex,isHome,review,link FROM [Config].[Testimonial] where isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(TestimonialCacheKeyWeb, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[TestimonialCacheKeyWeb];
    }
    // Keys for caching
    private const string VerticalsCacheKey = "Verticals";

    // Method to load verticals into cache
    public static DataTable LoadVerticals()
    {
        if (HttpContext.Current.Cache[VerticalsCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[Verticals]");
            HttpContext.Current.Cache.Insert(VerticalsCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[VerticalsCacheKey];
    }
    

    public static void ClearVerticalsCache()
    {
        HttpContext.Current.Cache.Remove(VerticalsCacheKey);
    }
    // Keys for caching
    private const string VerticalsWebCacheKey = "VerticalsWeb";
    public static DataTable LoadVerticalsWeb()
    {
        if (HttpContext.Current.Cache[VerticalsWebCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT top 7 VerticalsName,VerticalsImage,Alt,link  FROM [Config].[Verticals] where isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(VerticalsWebCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[VerticalsWebCacheKey];
    }
    // Keys for caching
    private const string VideoCacheKey = "Video";

    // Method to load videos into cache
    public static DataTable LoadVideo()
    {
        if (HttpContext.Current.Cache[VideoCacheKey] == null)
        {
            DataTable GenData = tableData.GetData("SELECT * FROM [Config].[Video]");
            HttpContext.Current.Cache.Insert(VideoCacheKey, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[VideoCacheKey];
    }

    // Method to clear the video cache
    public static void ClearVideoCache()
    {
        HttpContext.Current.Cache.Remove(VideoCacheKey);
    }
    // Keys for caching
    private const string VideoCacheKeyWeb = "VideoWeb";

    // Method to load videos into cache
    public static DataTable LoadVideoWeb()
    {
        if (HttpContext.Current.Cache[VideoCacheKeyWeb] == null)
        {
            DataTable GenData = tableData.GetData("SELECT [ProjectName]\r\n      ,[ProjectImage]\r\n      ,[Alt]\r\n      ,[locations]\r\n " +
                "     ,[link]\r\n      ,[isCompleted]\r\n      ,[NumIndex],isHome FROM [Config].[Video] where isactive='True' order by NumIndex");
            HttpContext.Current.Cache.Insert(VideoCacheKeyWeb, GenData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[VideoCacheKeyWeb];
    }

    // Keys for caching
    private const string JobCacheKey = "Job";

    // Method to load jobs into cache
    public static DataTable LoadJob()
    {
        if (HttpContext.Current.Cache[JobCacheKey] == null)
        {
            // Fetch data from the Job table
            DataTable jobData = tableData.GetData("SELECT * FROM [Config].[Job]");

            // Insert data into the cache with a 10-minute expiration
            HttpContext.Current.Cache.Insert(JobCacheKey, jobData, null, DateTime.Now.AddMinutes(10), System.Web.Caching.Cache.NoSlidingExpiration);
        }
        return (DataTable)HttpContext.Current.Cache[JobCacheKey];
    }

    // Method to clear the job cache
    public static void ClearJobCache()
    {
        HttpContext.Current.Cache.Remove(JobCacheKey);
    }


}