<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="1513daa6-a50e-4153-865a-c37c992a7e21" name="httpflow-text">
  <nodes>
    <node id="4be0d8c7-7d85-4724-9c3d-522db8ed1375" concept="TextGen.Generator" name="Httpyac">
      <properties>
        <name>Httpyac</name>
      </properties>
      <children role="mappings">
        <node id="8fc53b9f-43c7-4e2e-b476-42945271c17a" concept="TextGen.Mapping" name="HTTPFlow.ApiCollection">
          <properties>
            <conceptKey>HTTPFlow.ApiCollection</conceptKey>
          </properties>
          <children role="template">
            <node id="15f1d690-11bf-4210-893a-f82ba64f3c66" concept="TextGen.Template">
              <children role="parts">
                <node id="227447a5-d781-44c0-8fb1-c34d88b0ad55" concept="TextGen.Text" name="# ">
                  <properties>
                    <text># </text>
                  </properties>
                </node>
                <node id="eb46ce72-6726-4186-9c5a-3e661097c2df" concept="TextGen.Property" name="name">
                  <properties>
                    <conceptKey>name</conceptKey>
                  </properties>
                </node>
                <node id="8e621e75-bd3a-4c22-ba48-6a3b19a20512" concept="TextGen.Line" />
                <node id="c8b7868e-6a83-4758-8ee1-8a34ea7d3ed1" concept="TextGen.Line" />
                <node id="1ac7bd7e-0c8f-49a5-a9cd-cba76222e51f" concept="TextGen.Children" name="requests">
                  <properties>
                    <conceptKey>requests</conceptKey>
                  </properties>
                  <children role="separator">
                    <node id="ad49f961-d0d8-4b7a-a8cb-b42bee5ce909" concept="TextGen.Template">
                      <children role="parts">
                        <node id="b27d95eb-cd05-4cc3-bf93-7f9de9d28d83" concept="TextGen.Line" />
                        <node id="bae9a44a-3282-4ed3-a2a7-c59e1c68350a" concept="TextGen.Line" />
                      </children>
                    </node>
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="06af59d9-c14c-40a9-924f-60837fb1375e" concept="TextGen.Mapping" name="HTTPFlow.Request">
          <properties>
            <conceptKey>HTTPFlow.Request</conceptKey>
          </properties>
          <children role="template">
            <node id="70451c61-cc86-474b-90fa-fabd8418303d" concept="TextGen.Template">
              <children role="parts">
                <node id="9e7d5104-ef24-459c-b17e-aeb5e6573185" concept="TextGen.Text" name="### ">
                  <properties>
                    <text>### </text>
                  </properties>
                </node>
                <node id="23e2b52c-1d4e-416e-af3c-b940a0c006bc" concept="TextGen.Property" name="name">
                  <properties>
                    <conceptKey>name</conceptKey>
                  </properties>
                </node>
                <node id="c2e6ff77-ad95-4361-bd94-96c2856749d5" concept="TextGen.Line" />
                <node id="8e34c932-71bc-4638-9ae0-0b9222618e6b" concept="TextGen.Property" name="method">
                  <properties>
                    <conceptKey>method</conceptKey>
                  </properties>
                </node>
                <node id="a0f49d6e-c998-4d48-b02b-02016d9d812f" concept="TextGen.Text" name=" ">
                  <properties>
                    <text> </text>
                  </properties>
                </node>
                <node id="2d9af4a5-97b0-4d45-be56-132f44ee1744" concept="TextGen.Property" name="url">
                  <properties>
                    <conceptKey>url</conceptKey>
                  </properties>
                </node>
                <node id="156f10f2-147b-443c-91c6-3a99a1851987" concept="TextGen.WhenFilled" name="headers">
                  <properties>
                    <conceptKey>headers</conceptKey>
                  </properties>
                  <children role="body">
                    <node id="804e98f7-3424-4ec8-bd4e-965a9699906c" concept="TextGen.Template">
                      <children role="parts">
                        <node id="bb43193a-fc17-4ffc-8172-64e58c146a64" concept="TextGen.Line" />
                        <node id="7497b2d3-b884-494a-8d21-903b47e91713" concept="TextGen.Children" name="headers">
                          <properties>
                            <conceptKey>headers</conceptKey>
                          </properties>
                          <children role="separator">
                            <node id="078fec1e-a599-4c1f-9287-30628a293246" concept="TextGen.Template">
                              <children role="parts">
                                <node id="9fd1c7db-af50-43b1-9d74-0eccdd134169" concept="TextGen.Line" />
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="6ee01458-3368-484e-8c3e-a3b6c8574c3c" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="86d93f94-04be-4f1e-9995-f10144cbf5ef" concept="TextGen.Conditional" name="method">
                  <properties>
                    <conceptKey>method</conceptKey>
                    <value>POST</value>
                  </properties>
                  <children role="body">
                    <node id="51951dca-bcd4-4cd0-85f1-77593f65fea5" concept="TextGen.Template">
                      <children role="parts">
                        <node id="1c37d6c4-f6bb-4a3c-b7c0-16024b753ace" concept="TextGen.Line" />
                        <node id="da783c97-9ba4-4de5-94dc-185d1484687c" concept="TextGen.Line" />
                        <node id="73457eff-eb44-4770-b3d5-5faa193c1592" concept="TextGen.WhenFilled" name="body">
                          <properties>
                            <conceptKey>body</conceptKey>
                          </properties>
                          <children role="body">
                            <node id="e099baba-25c3-42b8-943a-cdfc5ae4ff22" concept="TextGen.Template">
                              <children role="parts">
                                <node id="c33560db-6ae7-4695-8f23-67b8416fd1de" concept="TextGen.Child" name="body">
                                  <properties>
                                    <conceptKey>body</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                          <children role="otherwise">
                            <node id="f3ffc989-795f-4698-ac00-59f6f1b86199" concept="TextGen.Template" />
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="75215f17-7067-4eca-93c8-eb8fd1fb2e2d" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="8b9af8d8-fc6f-4749-9de7-223873fffa29" concept="TextGen.Conditional" name="method">
                  <properties>
                    <conceptKey>method</conceptKey>
                    <value>PUT</value>
                  </properties>
                  <children role="body">
                    <node id="8328b2f8-bd5e-4ff0-815f-450488f5f6df" concept="TextGen.Template">
                      <children role="parts">
                        <node id="06f53c38-c6c0-4721-9d20-2cb75ce8f73c" concept="TextGen.Line" />
                        <node id="11079e5f-ff4e-4979-ba10-11eda40c3dfd" concept="TextGen.Line" />
                        <node id="7bfd6555-b920-4571-872e-afaadb87b22f" concept="TextGen.WhenFilled" name="body">
                          <properties>
                            <conceptKey>body</conceptKey>
                          </properties>
                          <children role="body">
                            <node id="3a5ded5b-f78f-468e-a5e3-1889ffa5676b" concept="TextGen.Template">
                              <children role="parts">
                                <node id="4e03175e-f217-4884-9eb5-57a493725ac5" concept="TextGen.Child" name="body">
                                  <properties>
                                    <conceptKey>body</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                          <children role="otherwise">
                            <node id="7bccd126-2099-4b40-a3b8-0b35e77a8c26" concept="TextGen.Template" />
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="f93cea9e-11b5-4fbe-9598-1db1809b39b9" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="c8529cd4-5871-4db1-baf7-d91c84a270ef" concept="TextGen.Conditional" name="method">
                  <properties>
                    <conceptKey>method</conceptKey>
                    <value>PATCH</value>
                  </properties>
                  <children role="body">
                    <node id="98f1594d-b1cf-4038-b116-e7d3899429f6" concept="TextGen.Template">
                      <children role="parts">
                        <node id="cb6efd98-b68a-4f7b-80a5-f2f89130b8ef" concept="TextGen.Line" />
                        <node id="ca60d5f2-e698-41d9-8d01-9390f4012736" concept="TextGen.Line" />
                        <node id="f9de1aad-62c0-45eb-951d-c5dc554f13d8" concept="TextGen.WhenFilled" name="body">
                          <properties>
                            <conceptKey>body</conceptKey>
                          </properties>
                          <children role="body">
                            <node id="40a5b283-fcd2-47f7-8cf5-9879935f7ebe" concept="TextGen.Template">
                              <children role="parts">
                                <node id="3790fd5d-1581-4dda-a64f-f16d63c740f6" concept="TextGen.Child" name="body">
                                  <properties>
                                    <conceptKey>body</conceptKey>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                          <children role="otherwise">
                            <node id="ca4f7f1d-e1d3-4018-8e61-eecb0f98870f" concept="TextGen.Template" />
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="079b0b35-a5c9-4489-8c60-0a6890a11828" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="82828093-905c-4da7-b3f4-1bcc191f495e" concept="TextGen.WhenFilled" name="assertions">
                  <properties>
                    <conceptKey>assertions</conceptKey>
                  </properties>
                  <children role="body">
                    <node id="f5723072-fa3a-4d57-88c1-f6763cd0f242" concept="TextGen.Template">
                      <children role="parts">
                        <node id="5cde7bcf-0424-47d0-a413-3fec36bbf58a" concept="TextGen.Line" />
                        <node id="c61fbb1a-2e3a-4d3a-b8b0-c0f8a873ddca" concept="TextGen.Line" />
                        <node id="629a53ac-50ea-433c-a876-ecc4907b11a4" concept="TextGen.Children" name="assertions">
                          <properties>
                            <conceptKey>assertions</conceptKey>
                          </properties>
                          <children role="separator">
                            <node id="907557a1-3eba-4ca5-9570-3dbc6b7751b1" concept="TextGen.Template">
                              <children role="parts">
                                <node id="1a352a55-e505-4503-a541-b42409fd4be8" concept="TextGen.Line" />
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="2719b566-0adb-47d7-89de-f3f13ee98d5f" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="98ecaea4-036e-4155-a5ec-2ee44d22c0a0" concept="TextGen.WhenFilled" name="exports">
                  <properties>
                    <conceptKey>exports</conceptKey>
                  </properties>
                  <children role="body">
                    <node id="d227dab5-81a8-4aac-bf76-a3804018b7d7" concept="TextGen.Template">
                      <children role="parts">
                        <node id="da84ce6f-5db3-487f-948b-85332704e503" concept="TextGen.Line" />
                        <node id="aa445552-ad9e-4e6a-a402-5736e86b2fdb" concept="TextGen.Line" />
                        <node id="518089df-e7be-4a53-8e22-85ea437dadcb" concept="TextGen.Children" name="exports">
                          <properties>
                            <conceptKey>exports</conceptKey>
                          </properties>
                          <children role="separator">
                            <node id="7d414b9b-546b-4f33-bdc0-ba7119aa40f8" concept="TextGen.Template">
                              <children role="parts">
                                <node id="80ce2b4a-b047-4c63-8aee-6dd9feb24d2e" concept="TextGen.Line" />
                              </children>
                            </node>
                          </children>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="8c4ca88e-7e36-4c28-82b7-f60fc505ec84" concept="TextGen.Template" />
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="be1379e4-8ec5-49b7-b7b5-cf92324f050c" concept="TextGen.Mapping" name="HTTPFlow.TextHeader">
          <properties>
            <conceptKey>HTTPFlow.TextHeader</conceptKey>
          </properties>
          <children role="template">
            <node id="b6ecec6f-4f65-40f7-bd2b-618d756ce3bd" concept="TextGen.Template">
              <children role="parts">
                <node id="881b9d05-48e6-4583-b3e2-c9ddd0c40394" concept="TextGen.Property" name="name">
                  <properties>
                    <conceptKey>name</conceptKey>
                  </properties>
                </node>
                <node id="722f93e0-60b8-408d-bfb0-485af09a82d8" concept="TextGen.Text" name=": ">
                  <properties>
                    <text>: </text>
                  </properties>
                </node>
                <node id="621454f6-17bb-4444-b9e0-731be6f9311f" concept="TextGen.Property" name="value">
                  <properties>
                    <conceptKey>value</conceptKey>
                  </properties>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="a15cc52d-1572-4959-8272-8fe0ad64f732" concept="TextGen.Mapping" name="HTTPFlow.VariableHeader">
          <properties>
            <conceptKey>HTTPFlow.VariableHeader</conceptKey>
          </properties>
          <children role="template">
            <node id="479f0855-1398-4438-8f34-25751d97a1e0" concept="TextGen.Template">
              <children role="parts">
                <node id="dbde8fe1-f882-4b98-a75b-4c65723762ec" concept="TextGen.Property" name="name">
                  <properties>
                    <conceptKey>name</conceptKey>
                  </properties>
                </node>
                <node id="37abaaff-6ab0-4d59-9159-a7ed40ff3040" concept="TextGen.Text" name=": ">
                  <properties>
                    <text>: </text>
                  </properties>
                </node>
                <node id="8ea87e8c-36ee-41cb-86cc-00b5129f89af" concept="TextGen.Property" name="prefix">
                  <properties>
                    <conceptKey>prefix</conceptKey>
                  </properties>
                </node>
                <node id="2cc84ec7-93e4-4eca-bfa1-00c75df2b6f2" concept="TextGen.Text" name="{{">
                  <properties>
                    <text>{{</text>
                  </properties>
                </node>
                <node id="87139842-141d-4449-bc7a-d57c467c7185" concept="TextGen.Reference" name="variable">
                  <properties>
                    <conceptKey>variable</conceptKey>
                    <unsetText>&lt;none&gt;</unsetText>
                    <unresolvedText>&lt;unresolved&gt;</unresolvedText>
                  </properties>
                </node>
                <node id="2ce56cb7-4fae-4ea7-b1dc-10696574ee2b" concept="TextGen.Text" name="}}">
                  <properties>
                    <text>}}</text>
                  </properties>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="7e65db55-6493-44bb-8d06-a4f1dc131fa4" concept="TextGen.Mapping" name="HTTPFlow.JsonBody">
          <properties>
            <conceptKey>HTTPFlow.JsonBody</conceptKey>
          </properties>
          <children role="template">
            <node id="c77f1282-878b-4de7-a3f9-0e393fa6695a" concept="TextGen.Template">
              <children role="parts">
                <node id="18a1fc75-f2e3-4efc-933d-81e23a31ab20" concept="TextGen.Property" name="value">
                  <properties>
                    <conceptKey>value</conceptKey>
                  </properties>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="19cd2f73-30a5-4a46-8b75-06d4a1b2f2a6" concept="TextGen.Mapping" name="HTTPFlow.Assertion">
          <properties>
            <conceptKey>HTTPFlow.Assertion</conceptKey>
          </properties>
          <children role="template">
            <node id="4a33882c-b55f-474c-b6ea-dfba39c7d857" concept="TextGen.Template">
              <children role="parts">
                <node id="3ffd7a74-e3f8-4d0c-b922-f2688edfd2c0" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Status</value>
                  </properties>
                  <children role="body">
                    <node id="059cc1e2-e0c8-4721-b53e-6dc46abf9506" concept="TextGen.Template">
                      <children role="parts">
                        <node id="3f622a36-038e-4495-a40d-3901fe6236ce" concept="TextGen.Text" name="{% client.test(&quot;Status ">
                          <properties>
                            <text>{% client.test("Status </text>
                          </properties>
                        </node>
                        <node id="4d706cbe-d2ad-41cd-93c3-6f0e24180950" concept="TextGen.Property" name="status">
                          <properties>
                            <conceptKey>status</conceptKey>
                          </properties>
                        </node>
                        <node id="953978f1-0e46-45c6-823f-3578054aeb70" concept="TextGen.Text" name="&quot;, function() { client.assert(response.status === ">
                          <properties>
                            <text>", function() { client.assert(response.status === </text>
                          </properties>
                        </node>
                        <node id="70b8abb6-fa63-4936-bfc1-60e643c5b028" concept="TextGen.Conditional" name="status">
                          <properties>
                            <conceptKey>status</conceptKey>
                            <value>OK</value>
                          </properties>
                          <children role="body">
                            <node id="9180004b-7b31-4450-896a-adbc0f23706b" concept="TextGen.Template">
                              <children role="parts">
                                <node id="93ae4e2b-95cc-467c-ad22-07b8e8d606c9" concept="TextGen.Text" name="200">
                                  <properties>
                                    <text>200</text>
                                  </properties>
                                </node>
                              </children>
                            </node>
                          </children>
                          <children role="otherwise">
                            <node id="465c6045-4529-4b6c-ad89-af26a9b05303" concept="TextGen.Template">
                              <children role="parts">
                                <node id="f706f6cf-f6a6-4f0b-bce7-d4d2be603766" concept="TextGen.Conditional" name="status">
                                  <properties>
                                    <conceptKey>status</conceptKey>
                                    <value>Created</value>
                                  </properties>
                                  <children role="body">
                                    <node id="47be7bf3-a68d-4bb9-ab4d-260a1557dd79" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="ba6c8d5b-ef2e-44c2-875c-8ad3c473c78a" concept="TextGen.Text" name="201">
                                          <properties>
                                            <text>201</text>
                                          </properties>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                  <children role="otherwise">
                                    <node id="fbead0e8-4f4d-4805-ba13-6c2e2d6e3105" concept="TextGen.Template">
                                      <children role="parts">
                                        <node id="66714f55-5d5a-4904-98ee-32399c8c8dd2" concept="TextGen.Conditional" name="status">
                                          <properties>
                                            <conceptKey>status</conceptKey>
                                            <value>Accepted</value>
                                          </properties>
                                          <children role="body">
                                            <node id="ef929baa-c4cb-40e8-82f1-35b27a4ebbe1" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="7a42c20f-8357-44cc-89bb-f7d01e01147b" concept="TextGen.Text" name="202">
                                                  <properties>
                                                    <text>202</text>
                                                  </properties>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                          <children role="otherwise">
                                            <node id="fb4f1c99-e99b-4f0c-ab07-c6d15793286a" concept="TextGen.Template">
                                              <children role="parts">
                                                <node id="fe243b9f-b7ad-485d-a17d-b87a2943f7ca" concept="TextGen.Conditional" name="status">
                                                  <properties>
                                                    <conceptKey>status</conceptKey>
                                                    <value>No Content</value>
                                                  </properties>
                                                  <children role="body">
                                                    <node id="b22b65ce-f319-484e-9528-acd0fa9fe9f0" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="e931bc24-9ad1-457b-9fe3-3b19a3a35e82" concept="TextGen.Text" name="204">
                                                          <properties>
                                                            <text>204</text>
                                                          </properties>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                  <children role="otherwise">
                                                    <node id="cfeebb1d-f4d7-436f-a23b-9b45d80a75c9" concept="TextGen.Template">
                                                      <children role="parts">
                                                        <node id="863d0b24-5c14-4578-9348-7fce9859878c" concept="TextGen.Conditional" name="status">
                                                          <properties>
                                                            <conceptKey>status</conceptKey>
                                                            <value>Bad Request</value>
                                                          </properties>
                                                          <children role="body">
                                                            <node id="e77f5888-25e6-4876-bad3-15d437e6e2f9" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="11de5d21-75e7-474b-8890-813f07315c08" concept="TextGen.Text" name="400">
                                                                  <properties>
                                                                    <text>400</text>
                                                                  </properties>
                                                                </node>
                                                              </children>
                                                            </node>
                                                          </children>
                                                          <children role="otherwise">
                                                            <node id="0cfa5811-61d7-49ef-a56e-26f370c80532" concept="TextGen.Template">
                                                              <children role="parts">
                                                                <node id="63a13bf2-1cc8-4f9e-aae4-150dd09161d8" concept="TextGen.Conditional" name="status">
                                                                  <properties>
                                                                    <conceptKey>status</conceptKey>
                                                                    <value>Unauthorized</value>
                                                                  </properties>
                                                                  <children role="body">
                                                                    <node id="94b63a30-0813-4af5-b245-314c57c82786" concept="TextGen.Template">
                                                                      <children role="parts">
                                                                        <node id="ae2f0ea9-7e3e-413f-b9ba-ed3eb886c790" concept="TextGen.Text" name="401">
                                                                          <properties>
                                                                            <text>401</text>
                                                                          </properties>
                                                                        </node>
                                                                      </children>
                                                                    </node>
                                                                  </children>
                                                                  <children role="otherwise">
                                                                    <node id="63b6e2c4-9bba-4822-85a2-f65234b8be60" concept="TextGen.Template">
                                                                      <children role="parts">
                                                                        <node id="94135587-f6f8-4a6b-810a-6b800f52e4ce" concept="TextGen.Conditional" name="status">
                                                                          <properties>
                                                                            <conceptKey>status</conceptKey>
                                                                            <value>Forbidden</value>
                                                                          </properties>
                                                                          <children role="body">
                                                                            <node id="612de5de-1c7f-4fc9-ab9f-ac2b5e2a7f9b" concept="TextGen.Template">
                                                                              <children role="parts">
                                                                                <node id="e5b8e4c2-276c-48be-9045-36e5321cbf19" concept="TextGen.Text" name="403">
                                                                                  <properties>
                                                                                    <text>403</text>
                                                                                  </properties>
                                                                                </node>
                                                                              </children>
                                                                            </node>
                                                                          </children>
                                                                          <children role="otherwise">
                                                                            <node id="a64ea53a-d073-4bd3-9a5d-e9ef1e79cbe8" concept="TextGen.Template">
                                                                              <children role="parts">
                                                                                <node id="0cc571cb-2701-4c92-91f9-74480950ce26" concept="TextGen.Conditional" name="status">
                                                                                  <properties>
                                                                                    <conceptKey>status</conceptKey>
                                                                                    <value>Not Found</value>
                                                                                  </properties>
                                                                                  <children role="body">
                                                                                    <node id="aaa3f9b4-7bcc-4003-9753-18c3e5bca006" concept="TextGen.Template">
                                                                                      <children role="parts">
                                                                                        <node id="d132a303-3db6-42e2-a31d-60a736a369dd" concept="TextGen.Text" name="404">
                                                                                          <properties>
                                                                                            <text>404</text>
                                                                                          </properties>
                                                                                        </node>
                                                                                      </children>
                                                                                    </node>
                                                                                  </children>
                                                                                  <children role="otherwise">
                                                                                    <node id="e0014316-8da9-41e4-bf60-adccb5498c02" concept="TextGen.Template">
                                                                                      <children role="parts">
                                                                                        <node id="301a2283-bc41-4541-ac93-97aa3cca0c7a" concept="TextGen.Conditional" name="status">
                                                                                          <properties>
                                                                                            <conceptKey>status</conceptKey>
                                                                                            <value>Method Not Allowed</value>
                                                                                          </properties>
                                                                                          <children role="body">
                                                                                            <node id="9c10dad5-489d-4837-8b60-92d3bde1c128" concept="TextGen.Template">
                                                                                              <children role="parts">
                                                                                                <node id="6fbcc962-69fa-4801-80dd-d53c19358bb8" concept="TextGen.Text" name="405">
                                                                                                  <properties>
                                                                                                    <text>405</text>
                                                                                                  </properties>
                                                                                                </node>
                                                                                              </children>
                                                                                            </node>
                                                                                          </children>
                                                                                          <children role="otherwise">
                                                                                            <node id="ac22cc4c-79f0-4002-af4f-b46310502093" concept="TextGen.Template">
                                                                                              <children role="parts">
                                                                                                <node id="678f61dd-240d-472d-ba55-405304b5d0e8" concept="TextGen.Conditional" name="status">
                                                                                                  <properties>
                                                                                                    <conceptKey>status</conceptKey>
                                                                                                    <value>Conflict</value>
                                                                                                  </properties>
                                                                                                  <children role="body">
                                                                                                    <node id="373382ae-9a6b-49e3-bc42-aeddc898a4e7" concept="TextGen.Template">
                                                                                                      <children role="parts">
                                                                                                        <node id="a7b47af5-462f-474c-a66d-5dca5388c9f1" concept="TextGen.Text" name="409">
                                                                                                          <properties>
                                                                                                            <text>409</text>
                                                                                                          </properties>
                                                                                                        </node>
                                                                                                      </children>
                                                                                                    </node>
                                                                                                  </children>
                                                                                                  <children role="otherwise">
                                                                                                    <node id="5633dfbe-94e9-48a6-839d-e02e2d432dbb" concept="TextGen.Template">
                                                                                                      <children role="parts">
                                                                                                        <node id="0d0a39bd-fb75-4c76-8ae5-29b3d503e1f2" concept="TextGen.Conditional" name="status">
                                                                                                          <properties>
                                                                                                            <conceptKey>status</conceptKey>
                                                                                                            <value>Gone</value>
                                                                                                          </properties>
                                                                                                          <children role="body">
                                                                                                            <node id="16b25086-e4ba-472b-b926-8c4bb3562655" concept="TextGen.Template">
                                                                                                              <children role="parts">
                                                                                                                <node id="dc2eb1fe-099c-49e0-90f8-2301152120ca" concept="TextGen.Text" name="410">
                                                                                                                  <properties>
                                                                                                                    <text>410</text>
                                                                                                                  </properties>
                                                                                                                </node>
                                                                                                              </children>
                                                                                                            </node>
                                                                                                          </children>
                                                                                                          <children role="otherwise">
                                                                                                            <node id="50952a89-6b19-42ca-8285-34bec66b91f8" concept="TextGen.Template">
                                                                                                              <children role="parts">
                                                                                                                <node id="bfddc5c9-6bed-496b-a254-06a17e5a45fa" concept="TextGen.Conditional" name="status">
                                                                                                                  <properties>
                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                    <value>Unprocessable Content</value>
                                                                                                                  </properties>
                                                                                                                  <children role="body">
                                                                                                                    <node id="a6e158dc-6ea3-445a-91f9-956331aa039a" concept="TextGen.Template">
                                                                                                                      <children role="parts">
                                                                                                                        <node id="14fcd49e-20f6-4222-a20f-659bb10997f0" concept="TextGen.Text" name="422">
                                                                                                                          <properties>
                                                                                                                            <text>422</text>
                                                                                                                          </properties>
                                                                                                                        </node>
                                                                                                                      </children>
                                                                                                                    </node>
                                                                                                                  </children>
                                                                                                                  <children role="otherwise">
                                                                                                                    <node id="fd0a2c45-a802-4395-a6e9-f732b65d9000" concept="TextGen.Template">
                                                                                                                      <children role="parts">
                                                                                                                        <node id="ef54c905-6b22-48fc-8160-ddd699fb216b" concept="TextGen.Conditional" name="status">
                                                                                                                          <properties>
                                                                                                                            <conceptKey>status</conceptKey>
                                                                                                                            <value>Too Many Requests</value>
                                                                                                                          </properties>
                                                                                                                          <children role="body">
                                                                                                                            <node id="a93b58f2-808a-4b09-94a8-94f19741b21d" concept="TextGen.Template">
                                                                                                                              <children role="parts">
                                                                                                                                <node id="31c925a7-9a43-44de-a8e5-0cdb12ea485e" concept="TextGen.Text" name="429">
                                                                                                                                  <properties>
                                                                                                                                    <text>429</text>
                                                                                                                                  </properties>
                                                                                                                                </node>
                                                                                                                              </children>
                                                                                                                            </node>
                                                                                                                          </children>
                                                                                                                          <children role="otherwise">
                                                                                                                            <node id="11c3ca58-7e47-43f3-9029-892a6de7fd03" concept="TextGen.Template">
                                                                                                                              <children role="parts">
                                                                                                                                <node id="f809f127-7fa3-4f38-9f6a-03dac0280031" concept="TextGen.Conditional" name="status">
                                                                                                                                  <properties>
                                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                                    <value>Internal Server Error</value>
                                                                                                                                  </properties>
                                                                                                                                  <children role="body">
                                                                                                                                    <node id="18b2b26c-24f9-4b33-b299-4040ccebec68" concept="TextGen.Template">
                                                                                                                                      <children role="parts">
                                                                                                                                        <node id="52181434-5a87-48aa-b620-918f908b6146" concept="TextGen.Text" name="500">
                                                                                                                                          <properties>
                                                                                                                                            <text>500</text>
                                                                                                                                          </properties>
                                                                                                                                        </node>
                                                                                                                                      </children>
                                                                                                                                    </node>
                                                                                                                                  </children>
                                                                                                                                  <children role="otherwise">
                                                                                                                                    <node id="d0abf273-d4c1-4d00-becd-8e84c0a451a1" concept="TextGen.Template">
                                                                                                                                      <children role="parts">
                                                                                                                                        <node id="f72e2a2d-7f9c-42a2-8ba8-114ef010c428" concept="TextGen.Conditional" name="status">
                                                                                                                                          <properties>
                                                                                                                                            <conceptKey>status</conceptKey>
                                                                                                                                            <value>Not Implemented</value>
                                                                                                                                          </properties>
                                                                                                                                          <children role="body">
                                                                                                                                            <node id="2a8ff87a-f3b3-403c-96da-6aa06bb3d11c" concept="TextGen.Template">
                                                                                                                                              <children role="parts">
                                                                                                                                                <node id="b7aab943-e2b7-49ff-a5f8-e3884b739d45" concept="TextGen.Text" name="501">
                                                                                                                                                  <properties>
                                                                                                                                                    <text>501</text>
                                                                                                                                                  </properties>
                                                                                                                                                </node>
                                                                                                                                              </children>
                                                                                                                                            </node>
                                                                                                                                          </children>
                                                                                                                                          <children role="otherwise">
                                                                                                                                            <node id="bf71769f-aceb-4cd4-a648-ca22bc6fbb77" concept="TextGen.Template">
                                                                                                                                              <children role="parts">
                                                                                                                                                <node id="78745114-86f8-491f-84c6-c3346dea7631" concept="TextGen.Conditional" name="status">
                                                                                                                                                  <properties>
                                                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                                                    <value>Bad Gateway</value>
                                                                                                                                                  </properties>
                                                                                                                                                  <children role="body">
                                                                                                                                                    <node id="2423f1a7-e6a1-4eb0-b217-ea7dcc76506d" concept="TextGen.Template">
                                                                                                                                                      <children role="parts">
                                                                                                                                                        <node id="5c6f7e29-56fc-4dd6-a742-507d1cbbe567" concept="TextGen.Text" name="502">
                                                                                                                                                          <properties>
                                                                                                                                                            <text>502</text>
                                                                                                                                                          </properties>
                                                                                                                                                        </node>
                                                                                                                                                      </children>
                                                                                                                                                    </node>
                                                                                                                                                  </children>
                                                                                                                                                  <children role="otherwise">
                                                                                                                                                    <node id="7ad53bf9-b5f9-4a52-a76d-5b2e15e783aa" concept="TextGen.Template">
                                                                                                                                                      <children role="parts">
                                                                                                                                                        <node id="ac8add64-a1fa-4ccc-bd8b-b096ad25d72f" concept="TextGen.Conditional" name="status">
                                                                                                                                                          <properties>
                                                                                                                                                            <conceptKey>status</conceptKey>
                                                                                                                                                            <value>Service Unavailable</value>
                                                                                                                                                          </properties>
                                                                                                                                                          <children role="body">
                                                                                                                                                            <node id="6286c734-dbe5-43e6-b979-0c4d53c403a0" concept="TextGen.Template">
                                                                                                                                                              <children role="parts">
                                                                                                                                                                <node id="1ca44d88-8b95-4f97-8687-caa0959374c4" concept="TextGen.Text" name="503">
                                                                                                                                                                  <properties>
                                                                                                                                                                    <text>503</text>
                                                                                                                                                                  </properties>
                                                                                                                                                                </node>
                                                                                                                                                              </children>
                                                                                                                                                            </node>
                                                                                                                                                          </children>
                                                                                                                                                          <children role="otherwise">
                                                                                                                                                            <node id="8e11e5ed-695c-4b3a-9c36-fc425aa80c34" concept="TextGen.Template">
                                                                                                                                                              <children role="parts">
                                                                                                                                                                <node id="361805cd-2044-4201-8775-ecdec1ef2623" concept="TextGen.Conditional" name="status">
                                                                                                                                                                  <properties>
                                                                                                                                                                    <conceptKey>status</conceptKey>
                                                                                                                                                                    <value>Gateway Timeout</value>
                                                                                                                                                                  </properties>
                                                                                                                                                                  <children role="body">
                                                                                                                                                                    <node id="2a05ff8f-cbe8-4948-b945-deec5abf8196" concept="TextGen.Template">
                                                                                                                                                                      <children role="parts">
                                                                                                                                                                        <node id="fc297ada-1fd0-4b42-9085-b04daf1bf838" concept="TextGen.Text" name="504">
                                                                                                                                                                          <properties>
                                                                                                                                                                            <text>504</text>
                                                                                                                                                                          </properties>
                                                                                                                                                                        </node>
                                                                                                                                                                      </children>
                                                                                                                                                                    </node>
                                                                                                                                                                  </children>
                                                                                                                                                                  <children role="otherwise">
                                                                                                                                                                    <node id="bdd19a14-d853-432a-9862-b061d6b684d5" concept="TextGen.Template" />
                                                                                                                                                                  </children>
                                                                                                                                                                </node>
                                                                                                                                                              </children>
                                                                                                                                                            </node>
                                                                                                                                                          </children>
                                                                                                                                                        </node>
                                                                                                                                                      </children>
                                                                                                                                                    </node>
                                                                                                                                                  </children>
                                                                                                                                                </node>
                                                                                                                                              </children>
                                                                                                                                            </node>
                                                                                                                                          </children>
                                                                                                                                        </node>
                                                                                                                                      </children>
                                                                                                                                    </node>
                                                                                                                                  </children>
                                                                                                                                </node>
                                                                                                                              </children>
                                                                                                                            </node>
                                                                                                                          </children>
                                                                                                                        </node>
                                                                                                                      </children>
                                                                                                                    </node>
                                                                                                                  </children>
                                                                                                                </node>
                                                                                                              </children>
                                                                                                            </node>
                                                                                                          </children>
                                                                                                        </node>
                                                                                                      </children>
                                                                                                    </node>
                                                                                                  </children>
                                                                                                </node>
                                                                                              </children>
                                                                                            </node>
                                                                                          </children>
                                                                                        </node>
                                                                                      </children>
                                                                                    </node>
                                                                                  </children>
                                                                                </node>
                                                                              </children>
                                                                            </node>
                                                                          </children>
                                                                        </node>
                                                                      </children>
                                                                    </node>
                                                                  </children>
                                                                </node>
                                                              </children>
                                                            </node>
                                                          </children>
                                                        </node>
                                                      </children>
                                                    </node>
                                                  </children>
                                                </node>
                                              </children>
                                            </node>
                                          </children>
                                        </node>
                                      </children>
                                    </node>
                                  </children>
                                </node>
                              </children>
                            </node>
                          </children>
                        </node>
                        <node id="27607410-88c7-4ba5-acba-11ab6c36e7be" concept="TextGen.Text" name="); }); %}">
                          <properties>
                            <text>); }); %}</text>
                          </properties>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="9a6c7e0b-5dde-4dd3-8cd1-14afb105c974" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="0c5e85f5-8002-4fd8-92fb-0bcec1586818" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Contains</value>
                  </properties>
                  <children role="body">
                    <node id="cc5dc33f-450e-49c3-bb9c-56535e9e0b40" concept="TextGen.Template">
                      <children role="parts">
                        <node id="58b9ba71-028f-49a1-91b0-7fc0ac7fffcd" concept="TextGen.Text" name="{% client.test(&quot;Response contains&quot;, function() { client.assert(response.body.includes(&quot;">
                          <properties>
                            <text>{% client.test("Response contains", function() { client.assert(response.body.includes("</text>
                          </properties>
                        </node>
                        <node id="85c71c82-4b8d-4744-96f4-8f7d4df83dd8" concept="TextGen.Property" name="value">
                          <properties>
                            <conceptKey>value</conceptKey>
                          </properties>
                        </node>
                        <node id="2a4b194f-9da9-4c20-94a7-d19a672e0107" concept="TextGen.Text" name="&quot;)); }); %}">
                          <properties>
                            <text>")); }); %}</text>
                          </properties>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="d16e0ffe-183d-40ab-948f-f1725f5e0ee2" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="f9b5cd77-88bd-4d17-9ae4-02e92cf25377" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Does not contain</value>
                  </properties>
                  <children role="body">
                    <node id="d5993413-6eaa-453e-81ac-69b5e5733e0f" concept="TextGen.Template">
                      <children role="parts">
                        <node id="81b82b0e-31d0-4aa0-8124-eb962ec67762" concept="TextGen.Text" name="{% client.test(&quot;Response does not contain&quot;, function() { client.assert(!response.body.includes(&quot;">
                          <properties>
                            <text>{% client.test("Response does not contain", function() { client.assert(!response.body.includes("</text>
                          </properties>
                        </node>
                        <node id="3b068214-f5aa-4de0-9bf4-21ee68c7af20" concept="TextGen.Property" name="value">
                          <properties>
                            <conceptKey>value</conceptKey>
                          </properties>
                        </node>
                        <node id="d592240f-6b5a-4ef1-856d-edbc8c39707a" concept="TextGen.Text" name="&quot;)); }); %}">
                          <properties>
                            <text>")); }); %}</text>
                          </properties>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="99c146d0-565c-4a3c-8cb7-31b9cb050fe1" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="300535d8-3194-4836-abe4-3110eee955a4" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Starts with</value>
                  </properties>
                  <children role="body">
                    <node id="e7f5de74-afa5-4952-99c8-ee4ba706fe7c" concept="TextGen.Template">
                      <children role="parts">
                        <node id="db4b7faf-d7f8-4d9a-a4b2-16959c8661f0" concept="TextGen.Text" name="{% client.test(&quot;Response starts with&quot;, function() { client.assert(response.body.startsWith(&quot;">
                          <properties>
                            <text>{% client.test("Response starts with", function() { client.assert(response.body.startsWith("</text>
                          </properties>
                        </node>
                        <node id="faff0c8e-4c82-4e45-9d25-e02b0f8b6fbe" concept="TextGen.Property" name="value">
                          <properties>
                            <conceptKey>value</conceptKey>
                          </properties>
                        </node>
                        <node id="ac0dcd04-f7ce-445f-94d5-427ccbe79a92" concept="TextGen.Text" name="&quot;)); }); %}">
                          <properties>
                            <text>")); }); %}</text>
                          </properties>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="47d11378-78e5-4970-96b3-9a18941bd4e7" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="926d77fd-42a2-4252-9565-f952aa0e3874" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Ends with</value>
                  </properties>
                  <children role="body">
                    <node id="54ea9fd4-37c9-45b8-9be3-3967427993c5" concept="TextGen.Template">
                      <children role="parts">
                        <node id="8eb7af87-80e5-406c-aef4-d3465b5544dd" concept="TextGen.Text" name="{% client.test(&quot;Response ends with&quot;, function() { client.assert(response.body.endsWith(&quot;">
                          <properties>
                            <text>{% client.test("Response ends with", function() { client.assert(response.body.endsWith("</text>
                          </properties>
                        </node>
                        <node id="3366a430-1e5c-4d50-a93c-df0831cadb02" concept="TextGen.Property" name="value">
                          <properties>
                            <conceptKey>value</conceptKey>
                          </properties>
                        </node>
                        <node id="890a29de-8ea2-4b03-b1bc-62620dc5ad5f" concept="TextGen.Text" name="&quot;)); }); %}">
                          <properties>
                            <text>")); }); %}</text>
                          </properties>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="cebe3244-6696-4319-9c96-ca2c827f4636" concept="TextGen.Template" />
                  </children>
                </node>
                <node id="a5967666-fc00-4458-ad9e-17aebcfd5571" concept="TextGen.Conditional" name="type">
                  <properties>
                    <conceptKey>type</conceptKey>
                    <value>Equals</value>
                  </properties>
                  <children role="body">
                    <node id="3bb4b01c-d01d-41cd-8288-49c666b97e6a" concept="TextGen.Template">
                      <children role="parts">
                        <node id="be43341f-5316-4fe8-b001-80a6c1f69125" concept="TextGen.Text" name="{% client.test(&quot;Response equals&quot;, function() { client.assert(response.body === &quot;">
                          <properties>
                            <text>{% client.test("Response equals", function() { client.assert(response.body === "</text>
                          </properties>
                        </node>
                        <node id="6ea06216-f059-4de5-983f-b5bab5bb8371" concept="TextGen.Property" name="value">
                          <properties>
                            <conceptKey>value</conceptKey>
                          </properties>
                        </node>
                        <node id="55c389d5-f83b-46dd-ace4-3bcb0f761d29" concept="TextGen.Text" name="&quot;)); }); %}">
                          <properties>
                            <text>")); }); %}</text>
                          </properties>
                        </node>
                      </children>
                    </node>
                  </children>
                  <children role="otherwise">
                    <node id="9973a37e-bd25-433e-9f04-1228d1e98b8a" concept="TextGen.Template" />
                  </children>
                </node>
              </children>
            </node>
          </children>
        </node>
        <node id="46b03ecc-7e88-4732-b05c-5653e4db9db5" concept="TextGen.Mapping" name="HTTPFlow.VariableExport">
          <properties>
            <conceptKey>HTTPFlow.VariableExport</conceptKey>
          </properties>
          <children role="template">
            <node id="52d7da57-b355-4114-aef0-77a8f6977405" concept="TextGen.Template">
              <children role="parts">
                <node id="6f98debd-2782-40a6-adfa-f2e86f3a8fef" concept="TextGen.Text" name="@">
                  <properties>
                    <text>@</text>
                  </properties>
                </node>
                <node id="5a2d9a8b-ffed-4283-863e-e0f4e76b6ddb" concept="TextGen.Property" name="name">
                  <properties>
                    <conceptKey>name</conceptKey>
                  </properties>
                </node>
                <node id="cef04c6c-b028-4455-9b00-5a21aa040fe8" concept="TextGen.Text" name=" = {{response.body.">
                  <properties>
                    <text> = {{response.body.</text>
                  </properties>
                </node>
                <node id="b03bd172-4a1b-4951-a23f-d13a31525f22" concept="TextGen.Property" name="jsonPath">
                  <properties>
                    <conceptKey>jsonPath</conceptKey>
                  </properties>
                </node>
                <node id="66de24f5-aa83-4b20-be7e-7b9a6cf23504" concept="TextGen.Text" name="}}">
                  <properties>
                    <text>}}</text>
                  </properties>
                </node>
              </children>
            </node>
          </children>
        </node>
      </children>
    </node>
  </nodes>
</model>