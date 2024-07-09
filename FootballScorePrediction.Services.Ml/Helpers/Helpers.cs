using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Services.Ml.Dtos;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

namespace FootballScorePrediction.Services.Ml.Helpers
{
    public class MlHelpers : IMlHelpers
    {
        public MlHelpers()
        {
            
        }

        private static AssemblyName _assemblyName;

        public List<dynamic> HandleNullFeatures(List<dynamic> featureData, bool deleteNullCols)
        {
            List<dynamic> proccessedData = new List<dynamic>();
            List<string> nullFields = new List<string>();

            foreach (var row in featureData)
            {
                var item = (IDictionary<string, object>)row;

                foreach (var key in item.Keys.ToList())
                {
                    if (item[key] == null)
                    {
                        if (deleteNullCols)
                        {
                            featureData.All(x => ((IDictionary<string, object>)x).Remove(key)); //delete null columns
                        }
                        else
                        {
                            item[key] = (float)0.0;
                        }
                       
                    }
                }
            }

            proccessedData = featureData;
 
            return proccessedData;
        }

        public IDataView DynamicListToDataView(List<dynamic> featureData, MLContext mlContext)
        {
            try
            {
                var properties = new List<DynamicTypeProperty>();

                foreach (dynamic feature in featureData.FirstOrDefault())
                {
                    Type type = feature.Value.GetType();
                    if (type != null)
                    {
                        properties.Add(new DynamicTypeProperty(feature.Key, type));
                    }
                }

                // create the new type
                var dynamicType = DynamicType.CreateDynamicType(properties);
                var schema = SchemaDefinition.Create(dynamicType);
                var dynamicList = DynamicType.CreateDynamicList(dynamicType);

                // get an action that will add to the list
                var addAction = DynamicType.GetAddAction(dynamicList);

                foreach (dynamic row in featureData)
                {
                    object[] rowValues = new object[properties.Count];
                    IDictionary<string, object> valueDict = (IDictionary<string, object>)row;
                    var valueArray = valueDict.Values.ToArray();
                    addAction.Invoke(valueArray);
                }

                var dataType = mlContext.Data.GetType();
                var loadMethodGeneric = dataType.GetMethods().First(method => method.Name == "LoadFromEnumerable" && method.IsGenericMethod);
                var loadMethod = loadMethodGeneric.MakeGenericMethod(dynamicType);
                IDataView dataView = (IDataView)loadMethod.Invoke(mlContext.Data, new[] { dynamicList, schema });

                return dataView;

            } catch (Exception ex)
            {
                return null;
            }
        }

        public string DataTableToCSV(DataTable datatable, char seperator)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < datatable.Columns.Count; i++)
            {
                sb.Append(datatable.Columns[i]);
                if (i < datatable.Columns.Count - 1)
                    sb.Append(seperator);
            }
            sb.AppendLine();
            foreach (DataRow dr in datatable.Rows)
            {
                for (int i = 0; i < datatable.Columns.Count; i++)
                {
                    sb.Append(dr[i].ToString());

                    if (i < datatable.Columns.Count - 1)
                        sb.Append(seperator);
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }


        public MulticlassClassificationTrainer GetTrainer(int trainerId)
        {

            if (trainerId == 1)
            {
                return MulticlassClassificationTrainer.LbfgsMaximumEntropy;
            }
            else if (trainerId == 2)
            {
                return MulticlassClassificationTrainer.FastForestOva;
            }
            else if (trainerId == 3)
            {
                return MulticlassClassificationTrainer.LbfgsLogisticRegressionOva;
            }
            else if (trainerId == 8)
            {
                return MulticlassClassificationTrainer.LightGbm;
            }
            else if (trainerId == 9)
            {
                return MulticlassClassificationTrainer.SdcaMaximumEntropy;
            }
            else if (trainerId == 1008)
            {
                return MulticlassClassificationTrainer.FastTreeOva;
            }
            //else if (trainerId == 1011)
            //{
            //    return MulticlassClassificationTrainer.AveragedPerceptronOva;
            //}
            else if (trainerId == 1012)
            {
                return MulticlassClassificationTrainer.LbfgsMaximumEntropy;
            }
            //else if (trainerId == 1013)
            //{
            //    return MulticlassClassificationTrainer.SgdCalibratedOva;
            //}
            //else if (trainerId == 1014)
            //{
            //    return MulticlassClassificationTrainer.SymbolicSgdLogisticRegressionOva;
            //}
            //else if (trainerId == 1015)
            //{
            //    return MulticlassClassificationTrainer.LinearSupportVectorMachinesOva;
            //}
            else
            {
                return MulticlassClassificationTrainer.SdcaMaximumEntropy;
            }


        }



    

        public object CreateObject(string[] PropertyNames, Type[] Types)
        {
            _assemblyName = new AssemblyName("DynamicInput");

            if (PropertyNames.Length != Types.Length)
            {
                Console.WriteLine("The number of property names should match their corresponding types number");
            }

            TypeBuilder DynamicClass = CreateTypeBuilder();
            CreateConstructor(DynamicClass);
            for (int ind = 0; ind < PropertyNames.Count(); ind++)
                CreateProperty(DynamicClass, PropertyNames[ind], Types[ind]);
            Type type = DynamicClass.CreateType();

            return Activator.CreateInstance(type);
        }

        public Type CreateType(DataViewSchema dataViewSchema)
        {
            _assemblyName = new AssemblyName("System.Dynamic.ExpandoObject");

            TypeBuilder DynamicClass = CreateTypeBuilder();
            CreateConstructor(DynamicClass);
            foreach (var item in dataViewSchema)
            {
                CreateProperty(DynamicClass, item.Name, item.Type.RawType);
            }

            return DynamicClass.CreateType();
        }

        private TypeBuilder CreateTypeBuilder()
        {
            AssemblyBuilder assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(_assemblyName, AssemblyBuilderAccess.Run);
            ModuleBuilder moduleBuilder = assemblyBuilder.DefineDynamicModule("MainModule");
            TypeBuilder typeBuilder = moduleBuilder.DefineType(_assemblyName.FullName
                                , TypeAttributes.Public |
                                TypeAttributes.Class |
                                TypeAttributes.AutoClass |
                                TypeAttributes.AnsiClass |
                                TypeAttributes.BeforeFieldInit |
                                TypeAttributes.AutoLayout
                                , null);
            return typeBuilder;
        }

        private static void CreateConstructor(TypeBuilder typeBuilder)
        {
            typeBuilder.DefineDefaultConstructor(MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName);
        }

        private void CreateProperty(TypeBuilder typeBuilder, string propertyName, Type propertyType)
        {
            FieldBuilder fieldBuilder = typeBuilder.DefineField("_" + propertyName, propertyType, FieldAttributes.Private);

            PropertyBuilder propertyBuilder = typeBuilder.DefineProperty(propertyName, PropertyAttributes.HasDefault, propertyType, null);
            MethodBuilder getPropMthdBldr = typeBuilder.DefineMethod("get_" + propertyName, MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig, propertyType, Type.EmptyTypes);
            ILGenerator getIl = getPropMthdBldr.GetILGenerator();

            getIl.Emit(OpCodes.Ldarg_0);
            getIl.Emit(OpCodes.Ldfld, fieldBuilder);
            getIl.Emit(OpCodes.Ret);

            MethodBuilder setPropMthdBldr = typeBuilder.DefineMethod("set_" + propertyName,
                  MethodAttributes.Public |
                  MethodAttributes.SpecialName |
                  MethodAttributes.HideBySig,
                  null, new[] { propertyType });

            ILGenerator setIl = setPropMthdBldr.GetILGenerator();
            Label modifyProperty = setIl.DefineLabel();
            Label exitSet = setIl.DefineLabel();

            setIl.MarkLabel(modifyProperty);
            setIl.Emit(OpCodes.Ldarg_0);
            setIl.Emit(OpCodes.Ldarg_1);
            setIl.Emit(OpCodes.Stfld, fieldBuilder);

            setIl.Emit(OpCodes.Nop);
            setIl.MarkLabel(exitSet);
            setIl.Emit(OpCodes.Ret);

            propertyBuilder.SetGetMethod(getPropMthdBldr);
            propertyBuilder.SetSetMethod(setPropMthdBldr);
        }


    }
}
