namespace CST324Lab3MyGuitarShop.api.Mappers
{
    public static class AutoReflectionMapper
    {
        public static TTarget? Map<TSource, TTarget>(TSource? source)
             where TTarget : new()
        {
            if (source == null)
            {
                return default;
            }

            var target = new TTarget();
            var sourceProps = typeof(TSource).GetProperties();
            var targetProps = typeof(TTarget).GetProperties();
            foreach (var prop in sourceProps)
            {
                var targetProp = targetProps.FirstOrDefault(p => p.Name == prop.Name &&
                                                                 p.PropertyType == prop.PropertyType
                                                                 && p.CanWrite);
                if (targetProp == null) continue;

                var value = prop.GetValue(source);
                targetProp.SetValue(target, value);

            }
            return target;
        }
    }
}
