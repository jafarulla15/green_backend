using Common.ViewModels;

namespace CommonBLL
{
    public static class MarkCounter
    {
        public static decimal CountTotalMark(MarkDistribution markDistribution)
        {
            decimal mark = 0;
            if (markDistribution.InCourse != null && markDistribution.InCourse > 0)
                mark += (decimal)markDistribution.InCourse;
            if (markDistribution.Mcq != null && markDistribution.Mcq > 0)
                mark += (decimal)markDistribution.Mcq;
            if (markDistribution.Tutorial != null && markDistribution.Tutorial > 0)
                mark += (decimal)markDistribution.Tutorial;
            if (markDistribution.Viva != null && markDistribution.Viva > 0)
                mark += (decimal)markDistribution.Viva;
            if (markDistribution.Written != null && markDistribution.Written > 0)
                mark += (decimal)markDistribution.Written;
            return mark;
        }
    }
}
