###### Login

`az login --use-device-code`

List registries in the selected subscription and set the name of the one to use:

```powershell
az acr list --query "[].{Name:name,ResourceGroup:resourceGroup}" --output table
$registryName = '<registry-name>'
az acr login --name $registryName
```

###### Build and push

```powershell
.\pipelines\cicd\images\images.ps1 -RegistryName $registryName -Tag latest
```

For CI, pass the commit SHA as the tag instead of `latest`.
